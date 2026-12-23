// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Abstractions.Renderers
{
    /// <summary>
    /// Defines a map renderer that can change the light and the detail of a style without loading
    /// the style again.
    /// </summary>
    public interface IAdjustableMapRenderer : IStyledMapRenderer
    {
        /// <summary>
        /// Changes the light and the detail of the map. The options stay when the style changes, so a
        /// style that doesn't have them ignores them, and the next one that does uses them. See
        /// <see cref="MapStyle.IsAdjustable"/>.
        /// </summary>
        ValueTask SetStyleOptionsAsync(
            MapStyleOptions mapStyleOptions,
            CancellationToken cancellationToken = default);
    }
}
