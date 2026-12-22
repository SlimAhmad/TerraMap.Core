// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Hosting;
using Microsoft.JSInterop;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Blazor;
using TerraMap.Samples.Blazor.Brokers.Maps;

namespace TerraMap.Samples.Blazor.Views.Pages
{
    public partial class MapPage : ComponentBase, IAsyncDisposable
    {
        private IWebMapRenderer webMapRenderer;
        private MapCamera mapCamera;
        private bool isMarkerShown = true;
        private bool isRouteShown = true;
        private bool isZoneShown = true;
        private bool isTopographic;
        private bool isTilted;
        private string status = "Tap a shape on the map.";

        [Inject]
        public MapBroker MapBroker { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        [Inject]
        public IWebHostEnvironment WebHostEnvironment { get; set; }

        public async ValueTask DisposeAsync()
        {
            MapBroker.TileRequested -= OnTileRequested;
            await this.webMapRenderer.DisposeAsync();
        }

        protected override void OnInitialized()
        {
            this.mapCamera = new MapCamera
            {
                Center = new Coordinate { Latitude = 6.5244, Longitude = 3.3792 },
                Zoom = 11
            };

            this.webMapRenderer = MapBroker.CreateWebMapRenderer(JSRuntime);
            this.webMapRenderer.CameraChanged += (_, arguments) => this.mapCamera = arguments.Camera;
            this.webMapRenderer.FeatureTapped += OnFeatureTapped;
            MapBroker.TileRequested += OnTileRequested;
        }

        private async Task AddMapAsync()
        {
            string pinFilePath = Path.Combine(WebHostEnvironment.WebRootPath, "pin.png");
            byte[] pin = await File.ReadAllBytesAsync(pinFilePath);
            await this.webMapRenderer.AddOrUpdateSourceAsync(SampleLayers.CreateFeatureSource());
            await this.webMapRenderer.AddOrUpdateImageAsync(SampleLayers.CreatePinImage(pin));
            await ShowTilesAsync();
            await ShowMarkerAsync();
            await ShowRouteAsync();
            await ShowZoneAsync();
        }

        private Task ShowMarkerAsync() =>
            ShowLayerAsync(this.isMarkerShown, SampleLayers.CreateMarkerLayer());

        private Task ShowRouteAsync() =>
            ShowLayerAsync(this.isRouteShown, SampleLayers.CreateRouteLayer());

        private Task ShowZoneAsync() =>
            ShowLayerAsync(this.isZoneShown, SampleLayers.CreateZoneLayer());

        private async Task ShowLayerAsync(bool isShown, MapLayer mapLayer)
        {
            if (isShown)
            {
                await this.webMapRenderer.AddOrUpdateLayerAsync(mapLayer);
            }
            else
            {
                await this.webMapRenderer.RemoveLayerByIdAsync(mapLayer.Id);
            }
        }

        private async Task ShowTilesAsync()
        {
            if (MapBroker.StyleUrl is not null)
            {
                return;
            }

            string mapSourceId = this.isTopographic
                ? MapBroker.TopographicSourceId
                : MapBroker.StreetSourceId;

            var mapSource = new MapSource
            {
                Id = mapSourceId,
                Type = MapSourceType.RasterTiles
            };

            await this.webMapRenderer.AddOrUpdateSourceAsync(mapSource);
            await this.webMapRenderer.AddOrUpdateLayerAsync(SampleLayers.CreateTileLayer(mapSourceId));
        }

        private async Task TiltAsync()
        {
            var tiltedCamera = new MapCamera
            {
                Center = this.mapCamera.Center,
                Zoom = this.mapCamera.Zoom,
                Bearing = this.isTilted ? 30 : 0,
                Pitch = this.isTilted ? 50 : 0
            };

            var cameraTransition = new CameraTransition
            {
                Type = CameraTransitionType.Ease,
                Duration = TimeSpan.FromMilliseconds(800)
            };

            await this.webMapRenderer.SetCameraAsync(tiltedCamera, cameraTransition);
        }

        private void OnTileRequested(object sender, EventArgs arguments) =>
            InvokeAsync(StateHasChanged);

        private void OnFeatureTapped(object sender, MapFeatureTappedEventArgs arguments)
        {
            InvokeAsync(() =>
            {
                this.status = $"Tapped: {arguments.FeatureId}";
                StateHasChanged();
            });
        }

        private void ShowFailure(Exception exception) =>
            this.status = (exception.InnerException ?? exception).Message;
    }
}
