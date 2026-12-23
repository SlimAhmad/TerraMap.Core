// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Threading;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Rendering.Skia;
using TerraMap.Samples.Avalonia.Brokers.Locations;
using TerraMap.Samples.Avalonia.Brokers.Maps;
using TerraMap.Samples.Avalonia.Brokers.Navigations;
using TerraMap.Samples.Avalonia.Brokers.Places;

namespace TerraMap.Samples.Avalonia.Views.Pages
{
    public partial class MapPage : Window
    {
        private readonly MapBroker mapBroker;
        private MapCamera mapCamera;
        private bool isReady;

        public MapPage()
        {
            InitializeComponent();
            this.mapBroker = new MapBroker();
            this.mapBroker.TileRequested += (_, _) => Dispatcher.UIThread.Post(ShowTileRequests);

            this.mapCamera = new MapCamera
            {
                Center = new Coordinate { Latitude = 6.5244, Longitude = 3.3792 },
                Zoom = 11
            };

            Marker.IsChecked = true;
            Route.IsChecked = true;
            Zone.IsChecked = true;
            Connect(Marker, SampleLayers.CreateMarkerLayer());
            Connect(Route, SampleLayers.CreateRouteLayer());
            Connect(Zone, SampleLayers.CreateZoneLayer());
            Topographic.IsCheckedChanged += (_, _) => ShowTiles();
            Tilt.IsCheckedChanged += (_, _) => Run(TiltAsync);
            MapLibre.IsCheckedChanged += (_, _) => Run(ShowRendererAsync);
            PickupPin.Moved += (_, _) => PickupPopup.IsOpen = false;
            PickupPin.Chosen += (_, _) => AskToConfirm();
            Confirm.Click += (_, _) => ConfirmPickup();
            Navigation.Click += (_, _) => ShowTripPage();
            Map.Ready += (_, _) => Run(AddMapAsync);
            Map.Failed += (_, eventArgs) => ShowFailure(eventArgs.Exception);
            Closed += (_, _) => Run(CloseAsync);
            Run(ShowRendererAsync);
        }

        private async ValueTask ShowRendererAsync()
        {
            this.isReady = false;
            IMapRenderer previousRenderer = Map.Renderer;

            ICanvasMapRenderer canvasMapRenderer = MapLibre.IsChecked is true
                ? this.mapBroker.CreateMapLibreMapRenderer()
                : this.mapBroker.CreateRasterMapRenderer();

            canvasMapRenderer.CameraChanged += (_, eventArgs) => this.mapCamera = eventArgs.Camera;

            canvasMapRenderer.FeatureTapped += (_, eventArgs) =>
                Dispatcher.UIThread.Post(() => Status.Text = $"Tapped: {eventArgs.FeatureId}");

            Tilt.IsEnabled = canvasMapRenderer.Capabilities.IsPitchSupported;
            Tilt.IsChecked = false;
            MapLibre.IsEnabled = false;
            Map.InitialCamera = CreateCamera(bearing: 0, pitch: 0);
            ShowTiles();
            Map.Renderer = canvasMapRenderer;

            if (previousRenderer is not null)
            {
                await previousRenderer.DisposeAsync();
            }
        }

        private async ValueTask AddMapAsync()
        {
            await Map.Renderer.AddOrUpdateSourceAsync(SampleLayers.CreateFeatureSource());
            await Map.Renderer.AddOrUpdateImageAsync(SampleLayers.CreatePinImage());
            this.isReady = true;
            await ShowLayerAsync(Marker, SampleLayers.CreateMarkerLayer());
            await ShowLayerAsync(Route, SampleLayers.CreateRouteLayer());
            await ShowLayerAsync(Zone, SampleLayers.CreateZoneLayer());
            MapLibre.IsEnabled = true;
        }

        private void Connect(CheckBox checkBox, MapLayer mapLayer) =>
            checkBox.IsCheckedChanged += (_, _) => Run(() => ShowLayerAsync(checkBox, mapLayer));

        private async ValueTask ShowLayerAsync(CheckBox checkBox, MapLayer mapLayer)
        {
            if (this.isReady is false)
            {
                return;
            }

            if (checkBox.IsChecked is true)
            {
                await Map.Renderer.AddOrUpdateLayerAsync(mapLayer);
            }
            else
            {
                await Map.Renderer.RemoveLayerByIdAsync(mapLayer.Id);
            }
        }

        private void ShowTiles()
        {
            bool isStyleShown = MapLibre.IsChecked is true && this.mapBroker.StyleUrl is not null;
            Topographic.IsEnabled = isStyleShown is false;

            string mapSourceId = Topographic.IsChecked is true
                ? MapBroker.TopographicSourceId
                : MapBroker.StreetSourceId;

            Map.MapViewService = this.mapBroker.CreateMapViewService(mapSourceId);
            Map.MapSourceId = isStyleShown ? null : mapSourceId;
        }

        private async ValueTask TiltAsync()
        {
            if (this.isReady is false)
            {
                return;
            }

            MapCamera tiltedCamera = Tilt.IsChecked is true
                ? CreateCamera(bearing: 30, pitch: 50)
                : CreateCamera(bearing: 0, pitch: 0);

            var cameraTransition = new CameraTransition
            {
                Type = CameraTransitionType.Ease,
                Duration = TimeSpan.FromMilliseconds(800)
            };

            await Map.Renderer.SetCameraAsync(tiltedCamera, cameraTransition);
        }

        private MapCamera CreateCamera(double bearing, double pitch)
        {
            return new MapCamera
            {
                Center = this.mapCamera.Center,
                Zoom = this.mapCamera.Zoom,
                Bearing = bearing,
                Pitch = pitch
            };
        }

        // An app would look up the address of the coordinate here.
        private void AskToConfirm()
        {
            PickupPopup.IsOpen = true;
            ShowPickup(action: "Chosen");
        }

        private void ConfirmPickup()
        {
            PickupPopup.IsOpen = false;
            ShowPickup(action: "Confirmed");
        }

        private void ShowPickup(string action)
        {
            Coordinate coordinate = PickupPin.Coordinate;
            Status.Text = $"{action}: {coordinate.Latitude:F5}, {coordinate.Longitude:F5}";
        }

        private void ShowTripPage()
        {
            ICanvasMapRenderer canvasMapRenderer = MapLibre.IsChecked is true
                ? this.mapBroker.CreateMapLibreMapRenderer()
                : this.mapBroker.CreateRasterMapRenderer();

            bool isStyleShown = MapLibre.IsChecked is true && this.mapBroker.StyleUrl is not null;

            var tripPage = new TripPage(
                canvasMapRenderer,
                mapViewService: this.mapBroker.CreateMapViewService(MapBroker.StreetSourceId),
                mapSourceId: isStyleShown ? null : MapBroker.StreetSourceId,
                locationBroker: new FixedLocationBroker(),
                navigationBroker: new NavigationBroker(),
                placeBroker: new PlaceBroker(),
                isSimulationOnly: true);

            var tripWindow = new Window
            {
                Title = "TerraMap navigation",
                Width = 480,
                Height = 760,
                Content = tripPage
            };

            tripWindow.Closed += (_, _) => Run(tripPage.DisposeAsync);
            tripWindow.Show(owner: this);
        }

        private async ValueTask CloseAsync()
        {
            await Map.Renderer.DisposeAsync();
            await this.mapBroker.DisposeAsync();
        }

        private async void Run(Func<ValueTask> function)
        {
            try
            {
                await function();
            }
            catch (Exception exception)
            {
                ShowFailure(exception);
            }
        }

        private void ShowTileRequests() =>
            TileRequests.Text = $"Tiles downloaded: {this.mapBroker.GetTileRequestCount()}";

        private void ShowFailure(Exception exception)
        {
            Status.Text = (exception.InnerException ?? exception).Message;
            MapLibre.IsEnabled = true;
        }
    }
}
