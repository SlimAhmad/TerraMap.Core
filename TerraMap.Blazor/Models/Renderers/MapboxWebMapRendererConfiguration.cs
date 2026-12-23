// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Styles;
using TerraMap.Core.Clients.TerraMaps;

namespace TerraMap.Blazor.Models.Renderers
{
    /// <summary>
    /// Represents the settings of a Mapbox web map renderer.
    /// </summary>
    public class MapboxWebMapRendererConfiguration
    {
        /// <summary>
        /// Gets or sets the public access token of the app's own Mapbox account. It's required. The
        /// browser receives it, so limit it to your own website in the Mapbox account. Read it from an
        /// environment variable or a secret store, and never put it in the source code.
        /// </summary>
        public string AccessToken { get; set; }

        /// <summary>
        /// Gets or sets the address of the folder that has the files of Mapbox GL JS. Mapbox's licence
        /// doesn't let TerraMap include them, so the browser downloads them from Mapbox.
        /// </summary>
        public string LibraryUrl { get; set; } = "https://api.mapbox.com/mapbox-gl-js/v3.37.1";

        /// <summary>
        /// Gets or sets the address of the Mapbox style to start with, or null to use
        /// <see cref="StyleJson"/>.
        /// </summary>
        public string StyleUrl { get; set; } = "mapbox://styles/mapbox/standard";

        /// <summary>
        /// Gets or sets the style to start with when <see cref="StyleUrl"/> is null. The default style
        /// is empty.
        /// </summary>
        public string StyleJson { get; set; } = """{"version":8,"sources":{},"layers":[]}""";

        /// <summary>
        /// Gets or sets the styles that the user can choose while the map is shown. The list
        /// starts with one style of Mapbox for each type.
        /// </summary>
        public List<MapStyle> MapStyles { get; set; } = MapboxStyles.CreateAll();

        /// <summary>
        /// Gets or sets the light and the detail that the map starts with. Only styles that can be
        /// adjusted use them, such as the Standard style of Mapbox.
        /// </summary>
        public MapStyleOptions StyleOptions { get; set; } = new MapStyleOptions();

        /// <summary>
        /// Gets or sets the clients that supply tiles. The key is the id of the tile source that
        /// uses the client. The tiles pass through .NET, so with Blazor Server the server downloads
        /// them. The renderer doesn't dispose the clients.
        /// </summary>
        public Dictionary<string, ITerraMapClient> TerraMapClients { get; set; } =
            new Dictionary<string, ITerraMapClient>();

        /// <summary>
        /// Gets or sets the factory for the logs, or null for no logs.
        /// </summary>
        public ILoggerFactory LoggerFactory { get; set; }
    }
}
