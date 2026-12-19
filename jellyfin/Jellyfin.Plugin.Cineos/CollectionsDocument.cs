using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Jellyfin.Plugin.Cineos;

/// <summary>GET /api/platform/v1/collections.</summary>
public class CollectionsDocument
{
    [JsonPropertyName("attribution")]
    public string Attribution { get; set; } = string.Empty;

    [JsonPropertyName("collections")]
    public List<CineosCollection> Collections { get; set; } = new();
}

/// <summary>One feeling and its films.</summary>
public class CineosCollection
{
    [JsonPropertyName("slug")]
    public string Slug { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("summary")]
    public string Summary { get; set; } = string.Empty;

    [JsonPropertyName("films")]
    public List<CineosFilm> Films { get; set; } = new();
}

/// <summary>A film in a collection: ids and CINEOS's reason.</summary>
public class CineosFilm
{
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("year")]
    public int Year { get; set; }

    [JsonPropertyName("tmdb_id")]
    public string? TmdbId { get; set; }

    [JsonPropertyName("imdb_id")]
    public string? ImdbId { get; set; }

    [JsonPropertyName("reason")]
    public string Reason { get; set; } = string.Empty;
}
