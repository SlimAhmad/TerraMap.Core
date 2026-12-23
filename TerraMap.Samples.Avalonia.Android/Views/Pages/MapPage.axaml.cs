// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Samples.Avalonia.Android.Brokers.Maps;
using TerraMap.Samples.Avalonia.Views.Pages;

namespace TerraMap.Samples.Avalonia.Android.Views.Pages
{
    public partial class MapPage : UserControl
    {
        private readonly string hint;
        private MapStyle shownMapStyle;
        private int tileFailureCount;
        private bool isReady;

        public MapPage()
        {
            InitializeComponent();
            this.hint = Status.Text;
        }

        public MapPage(MapBroker mapBroker)
            : this()
        {
            IMapRenderer mapRenderer = mapBroker.CreateMapRenderer();

            mapRenderer.FeatureTapped += (_, eventArgs) =>
                Dispatcher.UIThread.Post(() => Status.Text = $"Tapped: {eventArgs.FeatureId}");

            mapRenderer.TileFailed += (_, eventArgs) =>
                Dispatcher.UIThread.Post(() => ShowTileFailure(eventArgs.TileFailure));

            Map.InitialCamera = CreateStartCamera();
            PickupPin.Chosen += (_, eventArgs) => AskToConfirm(eventArgs.Coordinate);
            Confirm.Click += (_, _) => ConfirmPickup();
            Recenter.Click += OnRecenterClicked;
            Map.Ready += OnMapReady;
            Map.Failed += (_, eventArgs) => ShowFailure(eventArgs.Exception);
            List<MapStyle> mapStyles = ((IStyledMapRenderer)mapRenderer).MapStyles;
            StylePanel.IsVisible = mapStyles.Count > 0;
            StylePicker.ItemsSource = mapStyles;
            StylePicker.SelectedIndex = 0;
            StylePicker.SelectionChanged += async (_, _) => await ShowStyleAsync();
            LightPicker.ItemsSource = Enum.GetValues<MapLightType>();
            LightPicker.SelectedIndex = 0;
            LightPicker.SelectionChanged += async (_, _) => await ShowLightAsync();
            Map.MapViewService = mapBroker.CreateMapViewService();
            Map.MapSourceId = mapBroker.MapSourceId;
            Map.Renderer = mapRenderer;
        }

        private async void OnMapReady(object sender, EventArgs eventArgs)
        {
            this.isReady = true;
            Status.Text = this.hint;
            await ShowStyleAsync();

            try
            {
                await Map.Renderer.AddOrUpdateSourceAsync(SampleLayers.CreateFeatureSource());
                await Map.Renderer.AddOrUpdateImageAsync(SampleLayers.CreatePinImage());
                await Map.Renderer.AddOrUpdateLayerAsync(SampleLayers.CreateZoneLayer());
                await Map.Renderer.AddOrUpdateLayerAsync(SampleLayers.CreateRouteLayer());
                await Map.Renderer.AddOrUpdateLayerAsync(SampleLayers.CreateMarkerLayer());
            }
            catch (Exception exception)
            {
                ShowFailure(exception);
            }
        }

        private async Task ShowStyleAsync()
        {
            var selectedMapStyle = StylePicker.SelectedItem as MapStyle;

            if (this.isReady is false || selectedMapStyle is null || selectedMapStyle == this.shownMapStyle)
            {
                return;
            }

            StylePicker.IsEnabled = false;

            try
            {
                await ((IStyledMapRenderer)Map.Renderer).SetStyleAsync(selectedMapStyle);
                this.shownMapStyle = selectedMapStyle;
                LightPicker.IsVisible = selectedMapStyle.IsAdjustable;
            }
            catch (Exception exception)
            {
                // The map keeps its style when a change fails, so the list goes back to it.
                StylePicker.SelectedItem = this.shownMapStyle;
                ShowFailure(exception);
            }

            StylePicker.IsEnabled = true;
        }

        private async Task ShowLightAsync()
        {
            if (this.isReady is false || Map.Renderer is not IAdjustableMapRenderer adjustableMapRenderer)
            {
                return;
            }

            var mapStyleOptions = new MapStyleOptions();
            mapStyleOptions.Light = (MapLightType)LightPicker.SelectedItem;

            try
            {
                await adjustableMapRenderer.SetStyleOptionsAsync(mapStyleOptions);
            }
            catch (Exception exception)
            {
                ShowFailure(exception);
            }
        }

        private async void OnRecenterClicked(object sender, RoutedEventArgs eventArgs)
        {
            try
            {
                await Map.Renderer.SetCameraAsync(CreateStartCamera());
            }
            catch (Exception exception)
            {
                ShowFailure(exception);
            }
        }

        // An app would look up the address of the coordinate here.
        private void AskToConfirm(Coordinate coordinate)
        {
            PickupPopup.IsOpen = true;
            ShowPickup(action: "Chosen", coordinate);
        }

        private void ConfirmPickup()
        {
            PickupPopup.IsOpen = false;
            ShowPickup(action: "Confirmed", PickupPin.Coordinate);
        }

        private void ShowPickup(string action, Coordinate coordinate) =>
            Status.Text = $"{action}: {coordinate.Latitude:F5}, {coordinate.Longitude:F5}";

        private static MapCamera CreateStartCamera()
        {
            return new MapCamera
            {
                Center = new Coordinate { Latitude = 6.5244, Longitude = 3.3792 },
                Zoom = 11
            };
        }

        private async void ShowTileFailure(MapTileFailure mapTileFailure)
        {
            string text = DescribeTileFailure(mapTileFailure);
            Status.Text = text;
            int shownFailureCount = ++this.tileFailureCount;

            // The map asks again after 30 seconds if there was no answer, so silence means that it worked.
            if (mapTileFailure.StatusCode is null)
            {
                await Task.Delay(TimeSpan.FromSeconds(40));

                if (shownFailureCount == this.tileFailureCount && Status.Text == text)
                {
                    Status.Text = this.hint;
                }
            }
        }

        private static string DescribeTileFailure(MapTileFailure mapTileFailure)
        {
            return mapTileFailure.StatusCode is null
                ? "Some pictures of this map can't be loaded. Check the internet connection."
                : $"Some pictures of this map can't be loaded. The server answered {mapTileFailure.StatusCode}.";
        }

        private void ShowFailure(Exception exception) =>
            Status.Text = (exception.InnerException ?? exception).Message;
    }
}
