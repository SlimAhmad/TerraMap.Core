// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Blazor
{
    public abstract partial class WebMapRenderer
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

        private protected ValueTask ChangeStyleOptionsAsync(
            MapStyleOptions mapStyleOptions,
            CancellationToken cancellationToken)
        {
            return ChangeAsync(
                () => this.mapOrchestrationService.ModifyStyleOptionsAsync(mapStyleOptions, cancellationToken),
                cancellationToken);
        }
    }
}
