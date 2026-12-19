using System.Collections.Generic;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Controller.Providers;
using MediaBrowser.Model.Entities;

namespace Jellyfin.Plugin.Cineos;

/// <summary>Adds a "CINEOS" link to every film with a TMDB id.</summary>
public class CineosExternalUrlProvider : IExternalUrlProvider
{
    public string Name => "CINEOS";

    public IEnumerable<string> GetExternalUrls(BaseItem item)
    {
        if (item is Movie && item.TryGetProviderId(MetadataProvider.Tmdb, out var tmdb) && !string.IsNullOrEmpty(tmdb))
        {
            var baseUrl = (Plugin.Instance?.Configuration.BaseUrl ?? "https://cineosio.com").TrimEnd('/');
            yield return $"{baseUrl}/film/tmdb/{tmdb}";
        }
    }
}
