// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Hosting;
using Microsoft.JSInterop;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geofences;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Blazor;
using TerraMap.Markers.Clients.Markers;
using TerraMap.Samples.Blazor.Brokers.Drivers;
using TerraMap.Samples.Blazor.Brokers.Maps;
using TerraMap.Samples.Blazor.Models.Drivers;
using TerraMap.Views.Services.Views.MapViews;

namespace TerraMap.Samples.Blazor.Views.Pages
{
    /// <summary>
    /// Shows every driver of a ride-hailing app, and tells when one enters or leaves a zone.
    /// </summary>
    public partial class DriversPage : ComponentBase, IAsyncDisposable
    {
        private const int ShownAlertCount = 8;
        private readonly CancellationTokenSource followingCancellationTokenSource = new CancellationTokenSource();
        private readonly List<GeofenceAlert> geofenceAlerts = new List<GeofenceAlert>();
        private IWebMapRenderer webMapRenderer;
        private IMapViewService mapViewService;
        private MarkerClient markerClient;
        private MapCamera mapCamera;
        private string mapSourceId;
        private string status = "An alert appears here when a driver enters or leaves a blue zone.";
        private Task followingTask = Task.CompletedTask;

        [Inject]
        public DriverBroker DriverBroker { get; set; }

        [Inject]
        public MapBroker MapBroker { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        [Inject]
        public IWebHostEnvironment WebHostEnvironment { get; set; }

        public async ValueTask DisposeAsync()
        {
            DriverBroker.DriverAlerted -= OnDriverAlerted;
            await this.followingCancellationTokenSource.CancelAsync();
            await this.followingTask;

            if (this.markerClient is not null)
            {
                await this.markerClient.DisposeAsync();
            }

            await this.webMapRenderer.DisposeAsync();
        }

        protected override void OnInitialized()
        {
            this.mapCamera = new MapCamera
            {
                Center = new Coordinate { Latitude = 6.476, Longitude = 3.412 },
                Zoom = 12.5
            };

            this.webMapRenderer = MapBroker.CreateWebMapRenderer(JSRuntime);
            this.mapViewService = MapBroker.CreateMapViewService(MapBroker.StreetSourceId);
            this.mapSourceId = MapBroker.StyleUrl is null ? MapBroker.StreetSourceId : null;
        }

        private async Task AddDriversAsync()
        {
            byte[] car = await File.ReadAllBytesAsync(Path.Combine(WebHostEnvironment.WebRootPath, "car.png"));
            await this.webMapRenderer.AddOrUpdateImageAsync(SampleLayers.CreateCarImage(car));

            await this.webMapRenderer.AddOrUpdateSourceAsync(
                SampleLayers.CreateGeofenceSource(LagosZones.Geofences));

            await this.webMapRenderer.AddOrUpdateLayerAsync(SampleLayers.CreateGeofenceLayer());
            this.markerClient = new MarkerClient(this.webMapRenderer);
            DriverBroker.DriverAlerted += OnDriverAlerted;
            this.followingTask = FollowDriversAsync(this.followingCancellationTokenSource.Token);
        }

        private async Task FollowDriversAsync(CancellationToken cancellationToken)
        {
            long? version = null;

            try
            {
                while (true)
                {
                    VehicleLocationUpdate vehicleLocationUpdate =
                        await DriverBroker.GetDriverLocationsAsync(version, cancellationToken);

                    await this.markerClient.AddOrModifyMarkersAsync(
                        vehicleLocationUpdate.VehicleLocations.Select(CreateMarker).ToList(),
                        cancellationToken);

                    version = vehicleLocationUpdate.Version;
                }
            }
            catch (OperationCanceledException)
            { }
            catch (Exception exception)
            {
                ShowFailure(exception);
                await InvokeAsync(StateHasChanged);
            }
        }

        private static MarkerAnnotation CreateMarker(VehicleLocation vehicleLocation)
        {
            return new MarkerAnnotation
            {
                Id = vehicleLocation.VehicleId,
                Coordinate = vehicleLocation.Location.Coordinate,
                ImageId = SampleLayers.CarImageId
            };
        }

        private void OnDriverAlerted(object sender, GeofenceAlert geofenceAlert)
        {
            InvokeAsync(() =>
            {
                this.geofenceAlerts.Insert(index: 0, geofenceAlert);

                if (this.geofenceAlerts.Count > ShownAlertCount)
                {
                    this.geofenceAlerts.RemoveAt(ShownAlertCount);
                }

                StateHasChanged();
            });
        }

        private void ShowFailure(Exception exception) =>
            this.status = (exception.InnerException ?? exception).Message;
    }
}
