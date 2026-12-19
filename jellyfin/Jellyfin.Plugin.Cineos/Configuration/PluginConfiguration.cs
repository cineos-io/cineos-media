using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.Cineos.Configuration;

/// <summary>Settings for the CINEOS plugin.</summary>
public class PluginConfiguration : BasePluginConfiguration
{
    /// <summary>Gets or sets the CINEOS address. Change only for testing.</summary>
    public string BaseUrl { get; set; } = "https://cineosio.com";

    /// <summary>Gets or sets a value indicating whether the collections task may create collections.</summary>
    public bool BuildCollections { get; set; } = true;
}
