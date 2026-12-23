// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Abstractions.Renderers
{
    /// <summary>
    /// Defines a map renderer that can change the look of the map while it's shown, for example from
    /// streets to terrain.
    /// </summary>
    public interface IStyledMapRenderer : IMapRenderer
    {
        /// <summary>
        /// Gets the styles that the renderer was set up with, for example to list them in a menu.
        /// </summary>
        List<MapStyle> MapStyles { get; }

        /// <summary>
        /// Changes the style. The camera and the sources, layers and images that the app added stay,
        /// with the layers of the app above the style. When the change fails, the map keeps the
        /// style that it had.
        /// </summary>
        ValueTask SetStyleAsync(MapStyle mapStyle, CancellationToken cancellationToken = default);

        /// <summary>
        /// Changes to the first style in <see cref="MapStyles"/> of the given type. A type that no
        /// style has isn't supported.
        /// </summary>
        ValueTask SetStyleAsync(MapStyleType mapStyleType, CancellationToken cancellationToken = default);
    }
}
