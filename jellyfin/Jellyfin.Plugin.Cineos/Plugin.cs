using System;
using System.Collections.Generic;
using Jellyfin.Plugin.Cineos.Configuration;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;

namespace Jellyfin.Plugin.Cineos;

/// <summary>CINEOS for Jellyfin: a link to each film's CINEOS page, and feeling collections.</summary>
public class Plugin : BasePlugin<PluginConfiguration>, IHasWebPages
{
    public Plugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer)
        : base(applicationPaths, xmlSerializer)
    {
        Instance = this;
    }

    public static Plugin? Instance { get; private set; }

    public override string Name => "CINEOS";

    public override Guid Id => Guid.Parse("6b3b1d5e-3c2a-4f0e-9a51-0c1e05c1ce05");

    public override string Description =>
        "What a film does to you: a link to each film's CINEOS page, and collections of films that share a feeling.";

    public IEnumerable<PluginPageInfo> GetPages()
    {
        yield return new PluginPageInfo
        {
            Name = Name,
            EmbeddedResourcePath = GetType().Namespace + ".Configuration.configPage.html",
        };
    }
}
