// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Samples.Avalonia.Views.Pages;
using TerraMap.Samples.Maui.Brokers.Maps;
using TerraMap.Views.Services.Views.MapViews;

namespace TerraMap.Samples.Maui.Views.Pages
{
    public partial class MapPage : ContentPage
    {
        public MapPage(MapBroker mapBroker, IMapViewService mapViewService)
        {
            InitializeComponent();
            IMapRenderer mapRenderer = mapBroker.CreateMapRenderer(Platform.CurrentActivity);

            mapRenderer.FeatureTapped += (_, eventArgs) =>
                Dispatcher.Dispatch(() => Status.Text = $"Tapped: {eventArgs.FeatureId}");

            Map.InitialCamera = new MapCamera
            {
                Center = new Coordinate { Latitude = 6.5244, Longitude = 3.3792 },
                Zoom = 11
            };

            PickupPin.Moved += (_, _) => PickupPopup.IsOpen = false;
            PickupPin.Chosen += (_, eventArgs) => AskToConfirm(eventArgs.Coordinate);
            Map.Ready += OnMapReady;
            Map.Failed += (_, eventArgs) => ShowFailure(eventArgs.Exception);
            Map.MapViewService = mapViewService;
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

        // An app would look up the address of the coordinate here.
        private void AskToConfirm(Coordinate coordinate)
        {
            PickupPopup.Coordinate = coordinate;
            PickupPopup.IsOpen = true;
            ShowPickup(action: "Chosen", coordinate);
        }

        private void ConfirmPickup(object sender, EventArgs eventArgs)
        {
            PickupPopup.IsOpen = false;
            ShowPickup(action: "Confirmed", PickupPin.Coordinate);
        }

        private void ShowPickup(string action, Coordinate coordinate) =>
            Status.Text = $"{action}: {coordinate.Latitude:F5}, {coordinate.Longitude:F5}";

        private void ShowFailure(Exception exception) =>
            Status.Text = (exception.InnerException ?? exception).Message;
    }
}
