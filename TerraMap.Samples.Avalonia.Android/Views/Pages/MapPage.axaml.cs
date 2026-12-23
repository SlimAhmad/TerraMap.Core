// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Avalonia.Controls;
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

            Map.InitialCamera = new MapCamera
            {
                Center = new Coordinate { Latitude = 6.5244, Longitude = 3.3792 },
                Zoom = 11
            };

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

        private void ShowFailure(Exception exception) =>
            Status.Text = (exception.InnerException ?? exception).Message;
    }
}
