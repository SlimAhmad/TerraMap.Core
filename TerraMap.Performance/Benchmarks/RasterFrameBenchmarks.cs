// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------
using System;
using System.Linq;
using System.Threading.Tasks;
using BenchmarkDotNet.Attributes;
using SkiaSharp;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Performance.Brokers;
using TerraMap.Rendering.Raster;
using TerraMap.Rendering.Raster.Models.Renderers;

namespace TerraMap.Performance.Benchmarks
{
    public class RasterFrameBenchmarks
    {
        private const int Width = 1920;
        private const int Height = 1080;
        private readonly SKBitmap bitmap = new SKBitmap(Width, Height);
        private TerraMapClient terraMapClient;
        private RasterMapRenderer rasterMapRenderer;
        private MapSource markerSource;
        private SKCanvas canvas;
        private bool isMovedRight;

        [Params(100, 1_000, 10_000)]
        public int Markers { get; set; }

        [GlobalSetup]
        public async Task SetupAsync()
        {
            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.TileProvider = new LocalTileProvider();
            this.terraMapClient = new TerraMapClient(terraMapConfiguration);
            var rasterMapRendererConfiguration = new RasterMapRendererConfiguration();
            rasterMapRendererConfiguration.TerraMapClients["tiles"] = this.terraMapClient;
            this.rasterMapRenderer = new RasterMapRenderer(rasterMapRendererConfiguration);
            this.canvas = new SKCanvas(this.bitmap);
            this.markerSource = CreateMarkerSource();

            await this.rasterMapRenderer.InitializeAsync(new MapState
            {
                Camera = new MapCamera { Center = new Coordinate(), Zoom = 10 },
                Viewport = new MapViewport { Width = Width, Height = Height, PixelRatio = 1 }
            });

            await this.rasterMapRenderer.AddOrUpdateSourceAsync(
                new MapSource { Id = "tiles", Type = MapSourceType.RasterTiles });

            await this.rasterMapRenderer.AddOrUpdateSourceAsync(this.markerSource);

            await AddLayerAsync(mapSourceId: "tiles", MapLayerType.Raster, order: 0);
            await AddLayerAsync(mapSourceId: "markers", MapLayerType.Circle, order: 1);

            // The first frame asks for the tiles. Wait until they're there.
            await DrawFrameAsync();
            await Task.Delay(TimeSpan.FromSeconds(1));
            await DrawFrameAsync();
            EnsureTilesAreDrawn();
        }

        [Benchmark(Description = "Draw a frame")]
        public ValueTask DrawFrameAsync() =>
            this.rasterMapRenderer.DrawAsync(this.canvas);

        [Benchmark(Description = "Drag the map and draw")]
        public async Task DragMapAsync()
        {
            this.isMovedRight = !this.isMovedRight;
            await this.rasterMapRenderer.PanAsync(this.isMovedRight ? 10 : -10, 0);
            await this.rasterMapRenderer.DrawAsync(this.canvas);
        }

        [Benchmark(Description = "Replace all markers and draw")]
        public async Task ReplaceMarkersAsync()
        {
            await this.rasterMapRenderer.AddOrUpdateSourceAsync(this.markerSource);
            await this.rasterMapRenderer.DrawAsync(this.canvas);
        }

        [GlobalCleanup]
        public async Task CleanUpAsync()
        {
            await this.rasterMapRenderer.DisposeAsync();
            await this.terraMapClient.DisposeAsync();
            this.canvas.Dispose();
            this.bitmap.Dispose();
        }

        private async ValueTask AddLayerAsync(string mapSourceId, MapLayerType mapLayerType, int order)
        {
            await this.rasterMapRenderer.AddOrUpdateLayerAsync(new MapLayer
            {
                Id = mapSourceId,
                SourceId = mapSourceId,
                Type = mapLayerType,
                Order = order,
                IsVisible = true,
                MaximumZoom = 22
            });
        }

        private void EnsureTilesAreDrawn()
        {
            bool areTilesDrawn = Enumerable.Range(0, Width).Any(x =>
                this.bitmap.GetPixel(x, y: Height / 2 + 50) == LocalTileProvider.BackgroundColor);

            if (areTilesDrawn is false)
            {
                throw new InvalidOperationException("The map has no tiles, so the measurement would be wrong.");
            }
        }

        private MapSource CreateMarkerSource()
        {
            var random = new Random(Seed: 7);

            return new MapSource
            {
                Id = "markers",
                Type = MapSourceType.Features,

                Features = Enumerable.Range(0, Markers)
                    .Select(marker => new MapFeature
                    {
                        Id = marker.ToString(),
                        Geometry = new Coordinate
                        {
                            Latitude = random.NextDouble() - 0.5,
                            Longitude = random.NextDouble() * 2 - 1
                        }
                    })
                        .ToList()
            };
        }
    }
}
