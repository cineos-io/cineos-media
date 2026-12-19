using System.Collections.Generic;

namespace Jellyfin.Plugin.Cineos;

/// <summary>Which of a collection's films are in this library, by TMDB id, then IMDb id.</summary>
public static class Matcher
{
    /// <summary>A collection needs at least this many films in the library to be made.</summary>
    public const int MinimumFilms = 3;

    public static List<T> Match<T>(CineosCollection collection, IReadOnlyDictionary<string, T> byTmdb, IReadOnlyDictionary<string, T> byImdb)
        where T : class
    {
        var found = new List<T>();
        var seen = new HashSet<T>();
        foreach (var film in collection.Films)
        {
            T? item = null;
            if (film.TmdbId is { Length: > 0 } tmdb && byTmdb.TryGetValue(tmdb, out var t))
            {
                item = t;
            }
            else if (film.ImdbId is { Length: > 0 } imdb && byImdb.TryGetValue(imdb, out var i))
            {
                item = i;
            }

            if (item is not null && seen.Add(item))
            {
                found.Add(item);
            }
        }

        return found;
    }
}
