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
using TerraMap.Samples.Avalonia.Brokers.Maps;

namespace TerraMap.Samples.Avalonia.Views.Pages
{
    public partial class MapPage : Window
    {
        private readonly MapBroker mapBroker;

        public MapPage()
        {
            InitializeComponent();
            this.mapBroker = new MapBroker();
            this.mapBroker.TileRequested += (_, _) => Dispatcher.UIThread.Post(ShowTileRequests);
            this.mapBroker.Renderer.FeatureTapped += (_, eventArgs) => Status.Text = $"Tapped: {eventArgs.FeatureId}";

            Map.InitialCamera = new MapCamera
            {
                Center = new Coordinate { Latitude = 6.5244, Longitude = 3.3792 },
                Zoom = 11
            };

            Map.Ready += (_, _) => Run(AddMapAsync);
            Map.Failed += (_, eventArgs) => ShowFailure(eventArgs.Exception);
            Map.Renderer = this.mapBroker.Renderer;
            Attribution.Renderer = this.mapBroker.Renderer;
            Closed += (_, _) => Run(this.mapBroker.DisposeAsync);
        }

        private async ValueTask AddMapAsync()
        {
            await this.mapBroker.Renderer.AddOrUpdateSourceAsync(SampleLayers.CreateFeatureSource());
            await this.mapBroker.Renderer.AddOrUpdateImageAsync(SampleLayers.CreatePinImage());
            await ShowTilesAsync(isTopographic: false);

            Connect(Marker, SampleLayers.CreateMarkerLayer());
            Connect(Route, SampleLayers.CreateRouteLayer());
            Connect(Zone, SampleLayers.CreateZoneLayer());

            Topographic.IsCheckedChanged += (_, _) =>
                Run(() => ShowTilesAsync(Topographic.IsChecked is true));

            Marker.IsChecked = true;
            Route.IsChecked = true;
            Zone.IsChecked = true;
        }

        private void Connect(CheckBox checkBox, MapLayer mapLayer)
        {
            checkBox.IsCheckedChanged += (_, _) => Run(() =>
                checkBox.IsChecked is true
                    ? this.mapBroker.Renderer.AddOrUpdateLayerAsync(mapLayer)
                    : this.mapBroker.Renderer.RemoveLayerByIdAsync(mapLayer.Id));
        }

        private async ValueTask ShowTilesAsync(bool isTopographic)
        {
            string mapSourceId = isTopographic ? MapBroker.TopographicSourceId : MapBroker.StreetSourceId;

            var mapSource = new MapSource
            {
                Id = mapSourceId,
                Type = MapSourceType.RasterTiles
            };

            await this.mapBroker.Renderer.AddOrUpdateSourceAsync(mapSource);
            await this.mapBroker.Renderer.AddOrUpdateLayerAsync(SampleLayers.CreateTileLayer(mapSourceId));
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

        private void ShowFailure(Exception exception) =>
            Status.Text = (exception.InnerException ?? exception).Message;
    }
}
