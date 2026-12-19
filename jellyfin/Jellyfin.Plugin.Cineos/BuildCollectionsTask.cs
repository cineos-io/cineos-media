using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using Jellyfin.Data.Enums;
using MediaBrowser.Controller.Collections;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Entities;
using MediaBrowser.Model.Tasks;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.Cineos;

/// <summary>Gathers the library's films into CINEOS feeling collections.</summary>
public class BuildCollectionsTask : IScheduledTask
{
    private readonly ILibraryManager _library;
    private readonly ICollectionManager _collections;
    private readonly IHttpClientFactory _http;
    private readonly ILogger<BuildCollectionsTask> _log;

    public BuildCollectionsTask(
        ILibraryManager library,
        ICollectionManager collections,
        IHttpClientFactory http,
        ILogger<BuildCollectionsTask> log)
    {
        _library = library;
        _collections = collections;
        _http = http;
        _log = log;
    }

    public string Name => "Build CINEOS collections";

    public string Key => "CineosBuildCollections";

    public string Description => "Gathers your films into collections that share a feeling, from CINEOS.";

    public string Category => "CINEOS";

    public IEnumerable<TaskTriggerInfo> GetDefaultTriggers()
    {
        yield return new TaskTriggerInfo { Type = TaskTriggerInfo.TriggerWeekly, DayOfWeek = DayOfWeek.Sunday, TimeOfDayTicks = TimeSpan.FromHours(4).Ticks };
    }

    public async Task ExecuteAsync(IProgress<double> progress, CancellationToken cancellationToken)
    {
        var config = Plugin.Instance?.Configuration;
        if (config is null || !config.BuildCollections)
        {
            return;
        }

        var client = _http.CreateClient(nameof(BuildCollectionsTask));
        client.DefaultRequestHeaders.UserAgent.ParseAdd("Jellyfin.Plugin.Cineos/0.1.0");
        var url = config.BaseUrl.TrimEnd('/') + "/api/platform/v1/collections";
        var document = await client.GetFromJsonAsync<CollectionsDocument>(url, cancellationToken).ConfigureAwait(false);
        if (document is null || document.Collections.Count == 0)
        {
            return;
        }

        var movies = _library.GetItemList(new InternalItemsQuery
        {
            IncludeItemTypes = new[] { BaseItemKind.Movie },
            Recursive = true,
        });
        var byTmdb = new Dictionary<string, BaseItem>();
        var byImdb = new Dictionary<string, BaseItem>(StringComparer.OrdinalIgnoreCase);
        foreach (var movie in movies)
        {
            if (movie.TryGetProviderId(MetadataProvider.Tmdb, out var tmdb) && !string.IsNullOrEmpty(tmdb))
            {
                byTmdb.TryAdd(tmdb, movie);
            }

            if (movie.TryGetProviderId(MetadataProvider.Imdb, out var imdb) && !string.IsNullOrEmpty(imdb))
            {
                byImdb.TryAdd(imdb, movie);
            }
        }

        var done = 0;
        foreach (var collection in document.Collections)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var ids = Matcher.Match(collection, byTmdb, byImdb).Select(m => m.Id).ToList();
            if (ids.Count >= Matcher.MinimumFilms)
            {
                await Upsert(collection, ids, document.Attribution, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                _log.LogInformation("CINEOS: {Name} skipped, {Count} of its films are in this library", collection.Name, ids.Count);
            }

            progress.Report(100.0 * ++done / document.Collections.Count);
        }
    }

    private async Task Upsert(CineosCollection collection, List<Guid> ids, string attribution, CancellationToken cancellationToken)
    {
        var existing = _library.GetItemList(new InternalItemsQuery
        {
            IncludeItemTypes = new[] { BaseItemKind.BoxSet },
            Recursive = true,
            Name = collection.Name,
        }).FirstOrDefault();

        BaseItem boxSet;
        if (existing is not Folder folder)
        {
            boxSet = await _collections.CreateCollectionAsync(new CollectionCreationOptions
            {
                Name = collection.Name,
                ItemIdList = ids.Select(i => i.ToString("N")).ToArray(),
                IsLocked = true,
            }).ConfigureAwait(false);
        }
        else
        {
            boxSet = folder;
            var have = folder.GetLinkedChildren().Select(c => c.Id).ToHashSet();
            var missing = ids.Where(i => !have.Contains(i)).ToList();
            if (missing.Count > 0)
            {
                await _collections.AddToCollectionAsync(folder.Id, missing).ConfigureAwait(false);
            }
        }

        boxSet.Overview = collection.Summary + " " + attribution;
        await boxSet.UpdateToRepositoryAsync(ItemUpdateType.MetadataEdit, cancellationToken).ConfigureAwait(false);
        _log.LogInformation("CINEOS: {Name} holds {Count} films", collection.Name, ids.Count);
    }
}
