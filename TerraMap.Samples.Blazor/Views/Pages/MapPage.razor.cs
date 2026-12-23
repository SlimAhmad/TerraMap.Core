// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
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
using TerraMap.Blazor.Models.Renderers.Exceptions;
using TerraMap.Samples.Blazor.Brokers.Maps;

namespace TerraMap.Samples.Blazor.Views.Pages
{
    public partial class MapPage : ComponentBase, IAsyncDisposable
    {
        private IWebMapRenderer webMapRenderer;
        private IStyledMapRenderer styledMapRenderer;
        private List<MapStyle> mapStyles;
        private MapStyle shownMapStyle;
        private string mapStyleId;
        private MapLightType mapLightType;
        private bool isReady;
        private MapCamera mapCamera;
        private bool isMarkerShown = true;
        private bool isRouteShown = true;
        private bool isZoneShown = true;
        private bool isTilted;
        private string status = "Tap a shape on the map.";
        private string tileFailureText;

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
            this.webMapRenderer.TileFailed += OnTileFailed;
            MapBroker.TileRequested += OnTileRequested;
            this.styledMapRenderer = (IStyledMapRenderer)this.webMapRenderer;
            this.mapStyles = this.styledMapRenderer.MapStyles;

            // The renderer starts with this address, so the style is already there.
            this.shownMapStyle = this.mapStyles.Find(style =>
                style.StyleUrl is not null && style.StyleUrl == MapBroker.StyleUrl);

            this.mapStyleId = (this.shownMapStyle ?? this.mapStyles[0]).Id;
        }

        private async Task AddMapAsync()
        {
            await ShowStyleAsync();
            string pinFilePath = Path.Combine(WebHostEnvironment.WebRootPath, "pin.png");
            byte[] pin = await File.ReadAllBytesAsync(pinFilePath);
            await this.webMapRenderer.AddOrUpdateSourceAsync(SampleLayers.CreateFeatureSource());
            await this.webMapRenderer.AddOrUpdateImageAsync(SampleLayers.CreatePinImage(pin));
            await ShowMarkerAsync();
            await ShowRouteAsync();
            await ShowZoneAsync();
            this.isReady = true;
        }

        private async Task ShowStyleAsync()
        {
            MapStyle selectedMapStyle = this.mapStyles.Find(style => style.Id == this.mapStyleId);

            if (selectedMapStyle == this.shownMapStyle)
            {
                return;
            }

            // The old style can have refused pictures, and the new one says so itself.
            this.tileFailureText = null;

            try
            {
                await this.styledMapRenderer.SetStyleAsync(selectedMapStyle);
                this.shownMapStyle = selectedMapStyle;
                this.status = $"Style: {selectedMapStyle.Name}";
            }
            catch (WebMapRendererValidationException exception)
            {
                ShowStyleFailure(exception);
            }
            catch (WebMapRendererDependencyException exception)
            {
                ShowStyleFailure(exception);
            }
        }

        private async Task ShowLightAsync()
        {
            var mapStyleOptions = new MapStyleOptions();
            mapStyleOptions.Light = this.mapLightType;

            try
            {
                await ((IAdjustableMapRenderer)this.webMapRenderer).SetStyleOptionsAsync(mapStyleOptions);
                this.status = $"Light: {this.mapLightType}";
            }
            catch (Exception exception)
            {
                ShowFailure(exception);
            }
        }

        // The map keeps its style when a change fails, so the list goes back to it.
        private void ShowStyleFailure(Exception exception)
        {
            this.mapStyleId = this.shownMapStyle?.Id ?? this.mapStyleId;
            ShowFailure(exception);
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

        private void OnTileFailed(object sender, MapTileFailedEventArgs arguments)
        {
            InvokeAsync(() =>
            {
                this.tileFailureText = DescribeTileFailure(arguments.TileFailure);
                StateHasChanged();
            });
        }

        private static string DescribeTileFailure(MapTileFailure mapTileFailure)
        {
            return mapTileFailure.StatusCode is null
                ? "Some pictures of this map can't be loaded."
                : $"Some pictures of this map can't be loaded. The server answered {mapTileFailure.StatusCode}.";
        }

        private void ShowFailure(Exception exception) =>
            this.status = (exception.InnerException ?? exception).Message;
    }
}
