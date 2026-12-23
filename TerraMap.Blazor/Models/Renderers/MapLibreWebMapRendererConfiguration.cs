// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using TerraMap.Abstractions.Maps;
using TerraMap.Core.Clients.TerraMaps;

namespace TerraMap.Blazor.Models.Renderers
{
    /// <summary>
    /// Represents the settings of a MapLibre web map renderer.
    /// </summary>
    public class MapLibreWebMapRendererConfiguration
    {
        /// <summary>
        /// Gets or sets the address of the MapLibre style to start with, or null to use
        /// <see cref="StyleJson"/>. The browser downloads the style and the data it names, so don't
        /// put a secret in the address.
        /// </summary>
        public string StyleUrl { get; set; }

        /// <summary>
        /// Gets or sets the MapLibre style to start with. The default style is empty.
        /// </summary>
        public string StyleJson { get; set; } = """{"version":8,"sources":{},"layers":[]}""";

        /// <summary>
        /// Gets or sets the styles that the user can choose while the map is shown. The list
        /// is empty, because MapLibre comes without styles. Add the ones of your own server or of a
        /// provider whose terms you accept.
        /// </summary>
        public List<MapStyle> MapStyles { get; set; } = new List<MapStyle>();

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
