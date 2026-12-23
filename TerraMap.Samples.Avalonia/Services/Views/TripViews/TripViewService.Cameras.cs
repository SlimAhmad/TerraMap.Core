// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Samples.Avalonia.Models.Trips;

namespace TerraMap.Samples.Avalonia.Services.Views.TripViews
{
    public sealed partial class TripViewService
    {
        private const double DrivingZoom = 17;
        private const double SmallestMoveInMeters = 3;
        private const double LargestDeviationInMeters = 20;
        private const double LargestZoomDeviation = 0.5;

        private static readonly TimeSpan frameInterval = TimeSpan.FromSeconds(1.0 / 60);
        private CancellationTokenSource cameraCancellationTokenSource = new CancellationTokenSource();
        private MapCamera camera;
        private Coordinate cameraStart;
        private Coordinate cameraTarget;
        private Coordinate bearingCoordinate;
        private double carBearing;
        private volatile bool isCarReached;
        private volatile bool isMapMoved;

        /// <summary>
        /// Lets the map follow the car again after the user has moved it.
        /// </summary>
        public async ValueTask FollowAgainAsync()
        {
            StartFollowing();
            ShowTrip(Trip.Stage, Trip.Title, Trip.Detail);

            if (this.bearingCoordinate is not null)
            {
                await FollowCarAsync(this.bearingCoordinate);
            }
        }

        private void StartFollowing()
        {
            this.cameraStart = null;
            this.cameraTarget = null;
            this.isCarReached = false;
            this.isMapMoved = false;
        }

        private async ValueTask FollowCarAsync(Coordinate coordinate)
        {
            double bearing = GetBearing(coordinate);

            if (this.isMapMoved)
            {
                return;
            }

            this.cameraStart = this.camera?.Center ?? coordinate;
            this.cameraTarget = coordinate;

            await MoveCameraAsync(
                CreateCamera(coordinate, DrivingZoom, bearing),
                CameraTransitionType.Linear,
                movementDuration);
        }

        private ValueTask ShowCameraAsync(Coordinate coordinate, double zoom, double bearing) =>
            MoveCameraAsync(CreateCamera(coordinate, zoom, bearing), CameraTransitionType.Ease, locationInterval);

        private async ValueTask MoveCameraAsync(
            MapCamera newCamera,
            CameraTransitionType cameraTransitionType,
            TimeSpan duration)
        {
            await this.cameraCancellationTokenSource.CancelAsync();
            this.cameraCancellationTokenSource.Dispose();
            this.cameraCancellationTokenSource = new CancellationTokenSource();

            if (this.mapRenderer.Capabilities.IsCameraAnimationSupported)
            {
                var cameraTransition = new CameraTransition
                {
                    Type = cameraTransitionType,
                    Duration = duration
                };

                await this.mapRenderer.SetCameraAsync(newCamera, cameraTransition);
            }
            else if (cameraTransitionType is CameraTransitionType.Linear && this.camera is not null)
            {
                _ = GlideAsync(this.camera, newCamera, duration, this.cameraCancellationTokenSource.Token);
            }
            else
            {
                await this.mapRenderer.SetCameraAsync(newCamera);
            }
        }

        // The map that TerraMap draws by itself only jumps, so this moves it in small steps.
        private async Task GlideAsync(
            MapCamera start,
            MapCamera end,
            TimeSpan duration,
            CancellationToken cancellationToken)
        {
            using var frameTimer = new PeriodicTimer(frameInterval);
            long startTime = Environment.TickCount64;
            double fraction = 0;

            try
            {
                while (fraction < 1 && await frameTimer.WaitForNextTickAsync(cancellationToken))
                {
                    if (this.isMapMoved)
                    {
                        return;
                    }

                    fraction = Math.Min((Environment.TickCount64 - startTime) / duration.TotalMilliseconds, 1);
                    MapCamera nextCamera = GetCameraBetween(start, end, fraction);
                    await this.mapRenderer.SetCameraAsync(nextCamera, cancellationToken: cancellationToken);
                }
            }
            catch (OperationCanceledException)
            { }
            catch (Exception exception)
            {
                ShowTrip(Trip.Stage, Trip.Title, detail: DescribeFailure(exception));
            }
        }

        // Once the camera has reached the car, it only leaves the way when the user moves the map.
        private void OnCameraChanged(object sender, MapCameraChangedEventArgs eventArgs)
        {
            Coordinate start = this.cameraStart;
            Coordinate end = this.cameraTarget;
            this.camera = eventArgs.Camera;

            if (Trip.Stage is not TripStage.Driving || start is null || end is null)
            {
                return;
            }

            bool isZoomKept = Math.Abs(eventArgs.Camera.Zoom - DrivingZoom) < LargestZoomDeviation;

            if (this.isCarReached)
            {
                double deviation = GetDistanceToLine(eventArgs.Camera.Center, start, end);
                this.isMapMoved |= isZoomKept is false || deviation > LargestDeviationInMeters;
            }
            else
            {
                double distance = GetDistanceToLine(eventArgs.Camera.Center, end, end);
                this.isCarReached = isZoomKept && distance < LargestDeviationInMeters;
            }
        }

        // While the car stands still, its position moves a little in every direction.
        private double GetBearing(Coordinate coordinate)
        {
            this.bearingCoordinate ??= coordinate;
            (double east, double north) = GetOffset(this.bearingCoordinate, coordinate);

            if (Math.Sqrt((east * east) + (north * north)) >= SmallestMoveInMeters)
            {
                this.bearingCoordinate = coordinate;
                this.carBearing = ((Math.Atan2(east, north) * 180 / Math.PI) + 360) % 360;
            }

            return this.carBearing;
        }

        private static double GetDistanceToLine(Coordinate coordinate, Coordinate start, Coordinate end)
        {
            (double lineEast, double lineNorth) = GetOffset(start, end);
            (double east, double north) = GetOffset(start, coordinate);
            double squaredLength = (lineEast * lineEast) + (lineNorth * lineNorth);

            double fraction = squaredLength > 0
                ? Math.Clamp(((east * lineEast) + (north * lineNorth)) / squaredLength, min: 0, max: 1)
                : 0;

            double eastDistance = east - (lineEast * fraction);
            double northDistance = north - (lineNorth * fraction);

            return Math.Sqrt((eastDistance * eastDistance) + (northDistance * northDistance));
        }

        private static MapCamera GetCameraBetween(MapCamera start, MapCamera end, double fraction)
        {
            var center = new Coordinate
            {
                Latitude = GetNumberBetween(start.Center.Latitude, end.Center.Latitude, fraction),
                Longitude = GetNumberBetween(start.Center.Longitude, end.Center.Longitude, fraction)
            };

            double turn = ((end.Bearing - start.Bearing + 540) % 360) - 180;

            return CreateCamera(
                center,
                GetNumberBetween(start.Zoom, end.Zoom, fraction),
                bearing: (start.Bearing + (turn * fraction) + 360) % 360);
        }

        private static double GetNumberBetween(double start, double end, double fraction) =>
            start + ((end - start) * fraction);

        private static MapCamera CreateCamera(Coordinate center, double zoom, double bearing)
        {
            return new MapCamera
            {
                Center = center,
                Zoom = zoom,
                Bearing = bearing
            };
        }
    }
}
