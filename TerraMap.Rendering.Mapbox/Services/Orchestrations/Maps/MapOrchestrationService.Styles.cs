// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Rendering.Mapbox.Services.Orchestrations.Maps
{
    internal partial class MapOrchestrationService
    {
        public ValueTask ModifyStyleAsync(MapStyle mapStyle, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await ModifySceneStyleAsync(mapStyle, cancellationToken);
        },
        cancellationToken);

        public ValueTask ModifyStyleByTypeAsync(
            MapStyleType mapStyleType,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            MapStyle mapStyle =
                await this.sceneService.RetrieveStyleByTypeAsync(mapStyleType, cancellationToken);

            await ModifySceneStyleAsync(mapStyle, cancellationToken);
        },
        cancellationToken);

        public ValueTask ModifyStyleOptionsAsync(
            MapStyleOptions mapStyleOptions,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.sceneService.ModifyStyleOptionsAsync(mapStyleOptions, cancellationToken);
        },
        cancellationToken);

        private async ValueTask ModifySceneStyleAsync(MapStyle mapStyle, CancellationToken cancellationToken)
        {
            var sceneStyle = new SceneStyle
            {
                Style = mapStyle,
                TileCapabilities = await RetrieveTileCapabilitiesAsync(mapStyle, cancellationToken)
            };

            await this.sceneService.ModifyStyleAsync(sceneStyle, cancellationToken);
        }

        private async ValueTask<TileCapabilities> RetrieveTileCapabilitiesAsync(
            MapStyle mapStyle,
            CancellationToken cancellationToken)
        {
            return string.IsNullOrWhiteSpace(mapStyle?.TileSourceId)
                ? null
                : await this.mapTileService.RetrieveTileCapabilitiesAsync(mapStyle.TileSourceId, cancellationToken);
        }
    }
}
