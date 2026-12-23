// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using TerraMap.Abstractions.Geofences;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Providers.LocationFeed;
using TerraMap.Providers.LocationFeed.Models.Configurations;
using TerraMap.Samples.Blazor.Models.Drivers;
using TerraMap.Samples.Blazor.Models.Routes;

namespace TerraMap.Samples.Blazor.Brokers.Drivers
{
    /// <summary>
    /// Stands in for the server of a real app. There, the phone of each driver sends its position to
    /// the server, which passes it to the feed. Here simulated drivers do that. All visitors share the
    /// drivers, and only this class watches the zones, so each alert occurs once.
    /// </summary>
    public sealed class DriverBroker : IAsyncDisposable
    {
        private const double MetersPerSecond = 30;
        private const int DriversPerRoute = 8;
        private static readonly TimeSpan positionInterval = TimeSpan.FromSeconds(1);

        private static readonly List<RoutePath> routePaths =
            LagosRoutes.RoundTrips.Select(coordinates => new RoutePath(coordinates)).ToList();

        private readonly VehicleLocationFeedProvider vehicleLocationFeedProvider;
        private readonly TerraMapClient terraMapClient;
        private readonly ILogger<DriverBroker> logger;
        private readonly CancellationTokenSource drivingCancellationTokenSource = new CancellationTokenSource();
        private readonly Task drivingTask;
        private readonly Task watchingTask;

        public DriverBroker(ILogger<DriverBroker> logger)
        {
            this.logger = logger;

            this.vehicleLocationFeedProvider =
                new VehicleLocationFeedProvider(new VehicleLocationFeedConfiguration());

            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.VehicleLocationProvider = this.vehicleLocationFeedProvider;
            this.terraMapClient = new TerraMapClient(terraMapConfiguration);
            this.drivingTask = RunAsync(DriveAsync);
            this.watchingTask = RunAsync(WatchZonesAsync);
        }

        /// <summary>
        /// Occurs when a driver has entered or left a zone.
        /// </summary>
        public event EventHandler<GeofenceAlert> DriverAlerted;

        /// <summary>
        /// Gets the drivers that moved after the version, and waits until one has.
        /// </summary>
        public ValueTask<VehicleLocationUpdate> GetDriverLocationsAsync(
            long? changedAfterVersion,
            CancellationToken cancellationToken)
        {
            var vehicleLocationRequest = new VehicleLocationRequest();
            vehicleLocationRequest.ChangedAfterVersion = changedAfterVersion;

            return this.terraMapClient.VehicleLocationClient.RetrieveVehicleLocationsAsync(
                vehicleLocationRequest,
                cancellationToken);
        }

        public async ValueTask DisposeAsync()
        {
            await this.drivingCancellationTokenSource.CancelAsync();
            await Task.WhenAll(this.drivingTask, this.watchingTask);
            await this.terraMapClient.DisposeAsync();
        }

        private async Task DriveAsync(CancellationToken cancellationToken)
        {
            using var positionTimer = new PeriodicTimer(positionInterval);
            double drivenDistance = 0;

            do
            {
                await this.vehicleLocationFeedProvider.AddVehicleLocationsAsync(
                    CreateDriverLocations(drivenDistance),
                    cancellationToken);

                drivenDistance += MetersPerSecond * positionInterval.TotalSeconds;
            }
            while (await positionTimer.WaitForNextTickAsync(cancellationToken));
        }

        private async Task WatchZonesAsync(CancellationToken cancellationToken)
        {
            long? version = null;

            while (true)
            {
                VehicleLocationUpdate vehicleLocationUpdate =
                    await GetDriverLocationsAsync(version, cancellationToken);

                var geofenceAlertRequest = new GeofenceAlertRequest
                {
                    Geofences = LagosZones.Geofences,
                    VehicleLocations = vehicleLocationUpdate.VehicleLocations
                };

                List<GeofenceAlert> geofenceAlerts =
                    await this.terraMapClient.GeofenceAlertClient.TrackVehicleLocationsAsync(
                        geofenceAlertRequest,
                        cancellationToken);

                foreach (GeofenceAlert geofenceAlert in geofenceAlerts)
                {
                    DriverAlerted?.Invoke(this, geofenceAlert);
                }

                version = vehicleLocationUpdate.Version;
            }
        }

        private async Task RunAsync(Func<CancellationToken, Task> action)
        {
            try
            {
                await action(this.drivingCancellationTokenSource.Token);
            }
            catch (OperationCanceledException)
            { }
            catch (Exception exception)
            {
                this.logger.LogError(exception, message: "The simulated drivers stopped.");
            }
        }

        private static List<VehicleLocation> CreateDriverLocations(double drivenDistance)
        {
            var driverLocations = new List<VehicleLocation>();

            foreach (RoutePath routePath in routePaths)
            {
                for (int index = 0; index < DriversPerRoute; index++)
                {
                    double startDistance = routePath.Length * index / DriversPerRoute;

                    driverLocations.Add(new VehicleLocation
                    {
                        VehicleId = $"Driver {driverLocations.Count + 1}",

                        Location = new Location
                        {
                            Coordinate = routePath.GetCoordinate(
                                (startDistance + drivenDistance) % routePath.Length),

                            RecordedAt = DateTimeOffset.UtcNow
                        }
                    });
                }
            }

            return driverLocations;
        }
    }
}
