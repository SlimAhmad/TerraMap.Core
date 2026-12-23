// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.Mapbox
{
    public abstract partial class MapboxMapRenderer
    {
        /// <inheritdoc />
        public List<MapStyle> MapStyles { get; } = new List<MapStyle>();

        /// <inheritdoc />
        public ValueTask SetStyleAsync(MapStyle mapStyle, CancellationToken cancellationToken = default)
        {
            return ChangeAsync(
                () => this.mapOrchestrationService.ModifyStyleAsync(mapStyle, cancellationToken),
                cancellationToken);
        }

        /// <inheritdoc />
        public ValueTask SetStyleAsync(MapStyleType mapStyleType, CancellationToken cancellationToken = default)
        {
            return ChangeAsync(
                () => this.mapOrchestrationService.ModifyStyleByTypeAsync(mapStyleType, cancellationToken),
                cancellationToken);
        }

        /// <inheritdoc />
        public ValueTask SetStyleOptionsAsync(
            MapStyleOptions mapStyleOptions,
            CancellationToken cancellationToken = default)
        {
            return ChangeAsync(
                () => this.mapOrchestrationService.ModifyStyleOptionsAsync(mapStyleOptions, cancellationToken),
                cancellationToken);
        }
    }
}
