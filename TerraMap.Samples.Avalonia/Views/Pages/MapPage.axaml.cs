// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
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
        private MapStyle shownMapStyle;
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
            StylePicker.SelectionChanged += (_, _) => Run(ShowStyleAsync);
            Tilt.IsCheckedChanged += (_, _) => Run(TiltAsync);
            MapLibre.IsCheckedChanged += (_, _) => Run(ShowRendererAsync);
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

            canvasMapRenderer.TileFailed += (_, eventArgs) =>
                Dispatcher.UIThread.Post(() => ShowTileFailure(eventArgs.TileFailure));

            TileFailure.IsVisible = false;
            Tilt.IsEnabled = canvasMapRenderer.Capabilities.IsPitchSupported;
            Tilt.IsChecked = false;
            MapLibre.IsEnabled = false;
            Map.InitialCamera = CreateCamera(bearing: 0, pitch: 0);
            ListStyles(((IStyledMapRenderer)canvasMapRenderer).MapStyles);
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
            await ShowStyleAsync();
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

        // The other renderer keeps the chosen style if it has it.
        private void ListStyles(List<MapStyle> mapStyles)
        {
            string selectedStyleId = (StylePicker.SelectedItem as MapStyle)?.Id;
            StylePicker.ItemsSource = mapStyles;
            StylePicker.SelectedItem = mapStyles.Find(style => style.Id == selectedStyleId) ?? mapStyles[0];
            this.shownMapStyle = null;
        }

        private async ValueTask ShowStyleAsync()
        {
            var selectedMapStyle = StylePicker.SelectedItem as MapStyle;

            if (this.isReady is false || selectedMapStyle is null || selectedMapStyle == this.shownMapStyle)
            {
                return;
            }

            StylePicker.IsEnabled = false;
            TileFailure.IsVisible = false;

            try
            {
                await ((IStyledMapRenderer)Map.Renderer).SetStyleAsync(selectedMapStyle);
                this.shownMapStyle = selectedMapStyle;
            }
            catch (Exception exception)
            {
                // The map keeps its style when a change fails, so the list goes back to it.
                StylePicker.SelectedItem = this.shownMapStyle;
                ShowFailure(exception);
            }
            finally
            {
                StylePicker.IsEnabled = true;
            }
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

        private void ShowTileFailure(MapTileFailure mapTileFailure)
        {
            TileFailure.Text = DescribeTileFailure(mapTileFailure);
            TileFailure.IsVisible = true;
        }

        private static string DescribeTileFailure(MapTileFailure mapTileFailure)
        {
            return mapTileFailure.StatusCode is null
                ? "Some pictures of this map can't be loaded."
                : $"Some pictures of this map can't be loaded. The server answered {mapTileFailure.StatusCode}.";
        }

        private void ShowFailure(Exception exception)
        {
            Status.Text = (exception.InnerException ?? exception).Message;
            MapLibre.IsEnabled = true;
        }
    }
}
