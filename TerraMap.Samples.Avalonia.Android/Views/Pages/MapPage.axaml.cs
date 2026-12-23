// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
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
        public MapPage() =>
            InitializeComponent();

        public MapPage(MapBroker mapBroker)
            : this()
        {
            IMapRenderer mapRenderer = mapBroker.CreateMapRenderer();

            mapRenderer.FeatureTapped += (_, eventArgs) =>
                Dispatcher.UIThread.Post(() => Status.Text = $"Tapped: {eventArgs.FeatureId}");

            Map.InitialCamera = CreateStartCamera();
            PickupPin.Chosen += (_, eventArgs) => AskToConfirm(eventArgs.Coordinate);
            Confirm.Click += (_, _) => ConfirmPickup();
            Recenter.Click += OnRecenterClicked;
            Map.Ready += OnMapReady;
            Map.Failed += (_, eventArgs) => ShowFailure(eventArgs.Exception);
            Map.MapViewService = mapBroker.CreateMapViewService();
            Map.MapSourceId = mapBroker.MapSourceId;
            Map.Renderer = mapRenderer;
        }

        private async void OnMapReady(object sender, EventArgs eventArgs)
        {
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

        private void ShowFailure(Exception exception) =>
            Status.Text = (exception.InnerException ?? exception).Message;
    }
}
