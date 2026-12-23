// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Renderers;
using TerraMap.Markers.Clients.Markers;
using TerraMap.Markers.Models.Configurations;
using TerraMap.Samples.Avalonia.Brokers.Locations;
using TerraMap.Samples.Avalonia.Brokers.Navigations;
using TerraMap.Samples.Avalonia.Brokers.Places;
using TerraMap.Samples.Avalonia.Models.Trips;

namespace TerraMap.Samples.Avalonia.Services.Views.TripViews
{
    /// <summary>
    /// Runs the trip page: shows where the device is, takes a start and a destination, and guides
    /// there. Every method must be called on the UI thread.
    /// </summary>
    public sealed partial class TripViewService : IAsyncDisposable
    {
        private readonly IMapRenderer mapRenderer;
        private readonly ILocationBroker locationBroker;
        private readonly NavigationBroker navigationBroker;
        private readonly PlaceBroker placeBroker;
        private readonly MarkerClient markerClient;
        private CancellationTokenSource tripCancellationTokenSource;
        private Location deviceLocation;
        private Location location;
        private bool isSimulated;
        private bool isSimulatedArrivalShown;

        public TripViewService(
            IMapRenderer mapRenderer,
            ILocationBroker locationBroker,
            NavigationBroker navigationBroker,
            PlaceBroker placeBroker)
        {
            this.mapRenderer = mapRenderer;
            this.locationBroker = locationBroker;
            this.navigationBroker = navigationBroker;
            this.placeBroker = placeBroker;

            var markerConfiguration = new MarkerConfiguration
            {
                RouteLayerOrder = RouteOrder,
                MovementDuration = movementDuration,
                FramesPerSecond = 60
            };

            this.markerClient = new MarkerClient(mapRenderer, markerConfiguration);
        }

        public event EventHandler<TripView> TripChanged;

        public TripView Trip { get; private set; } = new TripView
        {
            Stage = TripStage.ChoosingDestination,
            Title = "Looking for your location",
            Detail = "You can also search for a start."
        };

        /// <summary>
        /// Prepares the map. Call it when the map is ready.
        /// </summary>
        public async ValueTask StartAsync()
        {
            await AddMapLayersAsync();
            this.locationBroker.LocationChanged += OnLocationChanged;
            this.markerClient.FollowingStopped += OnFollowingStopped;
            await this.locationBroker.StartListeningAsync();
        }

        /// <summary>
        /// Guides to the destination, and returns when the trip has arrived or was stopped.
        /// </summary>
        /// <param name="isSimulated">
        /// True to drive the route on the screen only, without moving the device. A trip that
        /// doesn't start where the device is always is.
        /// </param>
        /// <param name="isIn3D">
        /// True to look along the road from close by, with buildings and lanes if the map has them.
        /// </param>
        public async ValueTask DriveAsync(bool isSimulated, bool isIn3D)
        {
            if (Trip.IsStartPossible is false)
            {
                return;
            }

            using var cancellationTokenSource = new CancellationTokenSource();
            this.tripCancellationTokenSource = cancellationTokenSource;
            this.isSimulated = isSimulated || Trip.IsSimulationRequired;
            this.isDrivingIn3D = isIn3D && Is3DSupported;

            try
            {
                await GuideAsync(cancellationTokenSource.Token);
            }
            catch (OperationCanceledException) when (cancellationTokenSource.IsCancellationRequested)
            {
                await ShowRouteAsync(noRoute);
                ShowTrip(TripStage.ReadyToStart, title: "Trip stopped", detail: "Press Start to go again.");
            }
            catch (Exception exception)
            {
                ShowTrip(TripStage.ReadyToStart, title: "The trip ended", detail: DescribeFailure(exception));
            }
            finally
            {
                this.tripCancellationTokenSource = null;
                this.isSimulatedArrivalShown = this.isSimulated && Trip.Stage is TripStage.Arrived;
                this.isSimulated = false;
                this.isDrivingIn3D = false;
                await this.markerClient.StopFollowingAsync();
                await ShowStyleOptionsAsync();
                await ShowCarAsync(this.carCoordinate);
            }

            await ShowTripEndAsync();
        }

        public void Stop() =>
            this.tripCancellationTokenSource?.Cancel();

        public async ValueTask DisposeAsync()
        {
            Stop();
            this.previewCancellationTokenSource?.Cancel();
            this.locationBroker.LocationChanged -= OnLocationChanged;
            this.markerClient.FollowingStopped -= OnFollowingStopped;
            await this.markerClient.DisposeAsync();
        }

        private async ValueTask GuideAsync(CancellationToken cancellationToken)
        {
            ShowTrip(TripStage.FindingRoute, title: "Finding the route", detail: string.Empty);

            if (this.isSimulated)
            {
                await RemoveCarAsync();
                await UseLocationAsync(CreateSimulatedLocation(StartCoordinate));
            }

            // Following the car starts after the map has come close to it.
            Task cameraTask = Task.Delay(locationInterval, cancellationToken);
            await ShowStyleOptionsAsync();
            await ShowCameraAsync(StartCoordinate, CurrentDrivingZoom);

            NavigationSession trip = await this.navigationBroker.StartTripAsync(
                this.destination.Coordinate,
                this.isSimulated,
                cancellationToken);

            using var drivingCancellationTokenSource =
                CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            Task drivingTask = Task.CompletedTask;
            bool isArrived = false;

            try
            {
                await ShowRouteAsync(trip.Route.Path.Coordinates);
                await cameraTask;
                await FollowCarAsync();

                if (this.isSimulated)
                {
                    drivingTask = SimulateDriveAsync(
                        trip.Route.Path.Coordinates,
                        drivingCancellationTokenSource.Token);
                }

                while (isArrived is false)
                {
                    NavigationProgress progress =
                        await this.navigationBroker.GetNextProgressAsync(trip.Id, cancellationToken);

                    isArrived = progress.Status is NavigationStatus.Arrived;
                    await ShowProgressAsync(progress);
                }
            }
            finally
            {
                await drivingCancellationTokenSource.CancelAsync();
                await drivingTask;

                if (isArrived is false)
                {
                    await this.navigationBroker.StopTripAsync(trip.Id);
                }
            }
        }

        private async void OnLocationChanged(object sender, Location newLocation)
        {
            bool isFirstLocation = this.deviceLocation is null;
            this.deviceLocation = newLocation;

            if (this.isSimulated)
            {
                return;
            }

            try
            {
                await UseLocationAsync(newLocation);

                if (isFirstLocation && this.start is null)
                {
                    await PreviewTripAsync();
                }
            }
            catch (Exception exception)
            {
                ShowTrip(Trip.Stage, Trip.Title, detail: DescribeFailure(exception));
            }
        }

        private async ValueTask UseLocationAsync(Location newLocation)
        {
            this.location = newLocation;
            await this.navigationBroker.AddLocationAsync(newLocation);

            // After a simulated drive, the car stays at the destination and not where the device is.
            if (Trip.Stage is not TripStage.Driving && this.isSimulatedArrivalShown is false)
            {
                await ShowCarAsync(newLocation.Coordinate);
            }
        }

        private void ShowTrip(TripStage stage, string title, string detail)
        {
            Trip = new TripView
            {
                Stage = stage,
                Title = title,
                Detail = detail,
                StartName = this.start?.Name,
                DestinationName = this.destination?.Name,
                IsMapMoved = this.isMapMoved
            };

            TripChanged?.Invoke(this, Trip);
        }

        private static string DescribeFailure(Exception exception) =>
            (exception.InnerException ?? exception).Message;
    }
}
