// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Renderers;
using TerraMap.Markers.Clients.Markers;
using TerraMap.Markers.Models.Configurations;
using TerraMap.Samples.Avalonia.Brokers.Locations;
using TerraMap.Samples.Avalonia.Brokers.Navigations;
using TerraMap.Samples.Avalonia.Models.Trips;

namespace TerraMap.Samples.Avalonia.Services.Views.TripViews
{
    /// <summary>
    /// Runs the trip page: shows where the device is, takes a destination, and guides there. Every
    /// method must be called on the UI thread.
    /// </summary>
    public sealed partial class TripViewService : IAsyncDisposable
    {
        private readonly IMapRenderer mapRenderer;
        private readonly ILocationBroker locationBroker;
        private readonly NavigationBroker navigationBroker;
        private readonly MarkerClient markerClient;
        private CancellationTokenSource tripCancellationTokenSource;
        private Location location;
        private Coordinate destination;
        private bool isSimulated;

        public TripViewService(
            IMapRenderer mapRenderer,
            ILocationBroker locationBroker,
            NavigationBroker navigationBroker)
        {
            this.mapRenderer = mapRenderer;
            this.locationBroker = locationBroker;
            this.navigationBroker = navigationBroker;
            var markerConfiguration = new MarkerConfiguration();
            markerConfiguration.MovementDuration = locationInterval;
            this.markerClient = new MarkerClient(mapRenderer, markerConfiguration);
        }

        public event EventHandler<TripView> TripChanged;

        public TripView Trip { get; private set; } = new TripView
        {
            Stage = TripStage.ChoosingDestination,
            Title = "Tap the map to choose where to go",
            Detail = "Looking for your location"
        };

        /// <summary>
        /// Prepares the map. Call it when the map is ready.
        /// </summary>
        public async ValueTask StartAsync()
        {
            await AddMapLayersAsync();
            this.locationBroker.LocationChanged += OnLocationChanged;
            await this.locationBroker.StartListeningAsync();
        }

        public async ValueTask ChooseDestinationAsync(Coordinate coordinate)
        {
            if (Trip.IsRunning)
            {
                return;
            }

            this.destination = coordinate;
            await ShowRouteAsync(noRoute);
            await ShowDestinationAsync(coordinate);
            ShowTrip(TripStage.ReadyToStart, title: "Ready to go", detail: "Press Start, or tap another place");
        }

        /// <summary>
        /// Guides to the destination, and returns when the trip has arrived or was stopped.
        /// </summary>
        /// <param name="isSimulated">
        /// True to drive the route on the screen only, without moving the device.
        /// </param>
        public async ValueTask DriveAsync(bool isSimulated)
        {
            if (Trip.IsStartPossible is false)
            {
                return;
            }

            using var cancellationTokenSource = new CancellationTokenSource();
            this.tripCancellationTokenSource = cancellationTokenSource;
            this.isSimulated = isSimulated;

            try
            {
                await GuideAsync(cancellationTokenSource.Token);
            }
            catch (OperationCanceledException) when (cancellationTokenSource.IsCancellationRequested)
            {
                await ShowRouteAsync(noRoute);
                ShowTrip(TripStage.ReadyToStart, title: "Trip stopped", detail: "Press Start to go again");
            }
            catch (Exception exception)
            {
                ShowTrip(TripStage.ReadyToStart, title: "The trip ended", detail: DescribeFailure(exception));
            }
            finally
            {
                this.tripCancellationTokenSource = null;
                this.isSimulated = false;
            }
        }

        public void Stop() =>
            this.tripCancellationTokenSource?.Cancel();

        public async ValueTask DisposeAsync()
        {
            Stop();
            this.locationBroker.LocationChanged -= OnLocationChanged;
            await this.markerClient.DisposeAsync();
        }

        private async ValueTask GuideAsync(CancellationToken cancellationToken)
        {
            ShowTrip(
                TripStage.FindingRoute,
                title: this.location is null ? "Waiting for your location" : "Finding the route",
                detail: string.Empty);

            NavigationSession trip =
                await this.navigationBroker.StartTripAsync(this.destination, cancellationToken);

            using var drivingCancellationTokenSource =
                CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            Task drivingTask = Task.CompletedTask;
            bool isArrived = false;

            try
            {
                await ShowRouteAsync(trip.Route.Path.Coordinates);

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
            if (this.isSimulated)
            {
                return;
            }

            try
            {
                await UseLocationAsync(newLocation);
            }
            catch (Exception exception)
            {
                ShowTrip(Trip.Stage, Trip.Title, detail: DescribeFailure(exception));
            }
        }

        private async ValueTask UseLocationAsync(Location newLocation)
        {
            bool isFirstLocation = this.location is null;
            this.location = newLocation;
            await this.navigationBroker.AddLocationAsync(newLocation);

            if (Trip.Stage is not TripStage.Driving)
            {
                await ShowCarAsync(newLocation.Coordinate);
            }

            if (isFirstLocation)
            {
                await ShowCameraAsync(newLocation.Coordinate, ChoosingZoom, bearing: 0);

                if (Trip.Stage is TripStage.ChoosingDestination)
                {
                    ShowTrip(Trip.Stage, Trip.Title, detail: "The blue arrow shows where you are");
                }
            }
        }

        private void ShowTrip(TripStage stage, string title, string detail)
        {
            Trip = new TripView { Stage = stage, Title = title, Detail = detail };
            TripChanged?.Invoke(this, Trip);
        }

        private static string DescribeFailure(Exception exception) =>
            (exception.InnerException ?? exception).Message;
    }
}
