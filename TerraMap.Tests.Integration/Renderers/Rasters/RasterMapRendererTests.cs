// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using FluentAssertions;
using SkiaSharp;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Providers.OpenStreetMap;
using TerraMap.Providers.OpenStreetMap.Models.Configurations;
using TerraMap.Rendering.Raster;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Tests.Integration.Brokers;

namespace TerraMap.Tests.Integration.Renderers.Rasters
{
    [Collection(nameof(TileServerCollection))]
    public sealed class RasterMapRendererTests : IAsyncDisposable
    {
        private const string SourceId = "tiles";
        private readonly TerraMapClient terraMapClient;
        private readonly RasterMapRenderer rasterMapRenderer;

        public RasterMapRendererTests(TileServerBroker tileServerBroker)
        {
            var terraMapConfiguration = new TerraMapConfiguration();

            terraMapConfiguration.TileProvider = new OpenStreetMapTileProvider(new OpenStreetMapConfiguration
            {
                UserAgent = "TerraMapTests/1.0",
                TileUrlTemplate = tileServerBroker.TileUrlTemplate,
                MaximumZoom = TileFileBroker.MaximumZoom
            });

            this.terraMapClient = new TerraMapClient(terraMapConfiguration);
            var rasterMapRendererConfiguration = new RasterMapRendererConfiguration();
            rasterMapRendererConfiguration.TerraMapClients[SourceId] = this.terraMapClient;
            this.rasterMapRenderer = new RasterMapRenderer(rasterMapRendererConfiguration);
        }

        [Fact]
        public async Task ShouldDrawTilesOfTileServerAsync()
        {
            // given
            using var bitmap = new SKBitmap(width: 512, height: 512);
            using var canvas = new SKCanvas(bitmap);
            DateTimeOffset endDate = DateTimeOffset.UtcNow.AddSeconds(15);

            var mapState = new MapState
            {
                Camera = new MapCamera { Center = new Coordinate(), Zoom = 1 },
                Viewport = new MapViewport { Width = 512, Height = 512, PixelRatio = 1 }
            };

            var mapLayer = new MapLayer
            {
                Id = SourceId,
                SourceId = SourceId,
                Type = MapLayerType.Raster,
                IsVisible = true,
                MaximumZoom = 22
            };

            // when
            await this.rasterMapRenderer.InitializeAsync(mapState, TestContext.Current.CancellationToken);

            await this.rasterMapRenderer.AddOrUpdateSourceAsync(
                new MapSource { Id = SourceId, Type = MapSourceType.RasterTiles },
                TestContext.Current.CancellationToken);

            await this.rasterMapRenderer.AddOrUpdateLayerAsync(mapLayer, TestContext.Current.CancellationToken);

            do
            {
                await Task.Delay(millisecondsDelay: 50, TestContext.Current.CancellationToken);
                await this.rasterMapRenderer.DrawAsync(canvas, TestContext.Current.CancellationToken);
            }
            while (HasExpectedColors(bitmap) is false && DateTimeOffset.UtcNow < endDate);

            // then
            HasExpectedColors(bitmap).Should().BeTrue();
        }

        public async ValueTask DisposeAsync()
        {
            await this.rasterMapRenderer.DisposeAsync();
            await this.terraMapClient.DisposeAsync();
        }

        private static bool HasExpectedColors(SKBitmap bitmap)
        {
            return bitmap.GetPixel(x: 128, y: 128) == TileFileBroker.GetTileColor(zoom: 1, x: 0, y: 0)
                && bitmap.GetPixel(x: 384, y: 128) == TileFileBroker.GetTileColor(zoom: 1, x: 1, y: 0)
                && bitmap.GetPixel(x: 128, y: 384) == TileFileBroker.GetTileColor(zoom: 1, x: 0, y: 1)
                && bitmap.GetPixel(x: 384, y: 384) == TileFileBroker.GetTileColor(zoom: 1, x: 1, y: 1);
        }
    }
}
