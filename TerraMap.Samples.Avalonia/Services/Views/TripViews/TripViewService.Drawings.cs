// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Samples.Avalonia.Models.Trips;
using TerraMap.Samples.Avalonia.Views.Pages;

namespace TerraMap.Samples.Avalonia.Services.Views.TripViews
{
    public sealed partial class TripViewService
    {
        private const double ChoosingZoom = 15;
        private const double DrivingZoom = 17;
        private const double SmallestMoveInMeters = 3;
        private static readonly List<Coordinate> noRoute = new List<Coordinate>();
        private Coordinate cameraCoordinate;
        private double cameraBearing;

        private async ValueTask AddMapLayersAsync()
        {
            await this.mapRenderer.AddOrUpdateImageAsync(SampleLayers.CreatePinImage());
            await this.mapRenderer.AddOrUpdateImageAsync(TripLayers.CreateCarImage());
            await ShowRouteAsync(noRoute);
            await this.mapRenderer.AddOrUpdateSourceAsync(TripLayers.CreateDestinationSource());
            await this.mapRenderer.AddOrUpdateLayerAsync(TripLayers.CreateRouteLayer());
            await this.mapRenderer.AddOrUpdateLayerAsync(TripLayers.CreateDestinationLayer());
        }

        private ValueTask ShowRouteAsync(List<Coordinate> path) =>
            this.mapRenderer.AddOrUpdateSourceAsync(TripLayers.CreateRouteSource(path));

        private ValueTask ShowDestinationAsync(Coordinate coordinate) =>
            this.mapRenderer.AddOrUpdateSourceAsync(TripLayers.CreateDestinationSource(coordinate));

        private async ValueTask ShowCarAsync(Coordinate coordinate)
        {
            var carMarker = new MarkerAnnotation
            {
                Id = "car",
                Coordinate = coordinate,
                ImageId = TripLayers.CarImageId
            };

            await this.markerClient.AddOrModifyMarkersAsync(new List<MarkerAnnotation> { carMarker });
        }

        private async ValueTask ShowProgressAsync(NavigationProgress progress)
        {
            Coordinate coordinate = progress.RouteCoordinate ?? progress.Location.Coordinate;

            if (progress.Status is NavigationStatus.Rerouted)
            {
                await ShowRouteAsync(progress.Route.Path.Coordinates);
            }

            ShowTrip(
                progress.Status is NavigationStatus.Arrived ? TripStage.Arrived : TripStage.Driving,
                title: DescribeProgress(progress),
                detail: DescribeRemainder(progress));

            await ShowCarAsync(coordinate);
            await ShowCameraAsync(coordinate, DrivingZoom, bearing: GetBearing(coordinate));
        }

        private async ValueTask ShowCameraAsync(Coordinate coordinate, double zoom, double bearing)
        {
            this.cameraBearing = bearing;

            var mapCamera = new MapCamera
            {
                Center = coordinate,
                Zoom = zoom,
                Bearing = bearing
            };

            var cameraTransition = new CameraTransition
            {
                Type = CameraTransitionType.Ease,
                Duration = locationInterval
            };

            await this.mapRenderer.SetCameraAsync(
                mapCamera,
                this.mapRenderer.Capabilities.IsCameraAnimationSupported ? cameraTransition : null);
        }

        // While the car stands still, its position moves a little in every direction.
        private double GetBearing(Coordinate coordinate)
        {
            this.cameraCoordinate ??= coordinate;
            (double east, double north) = GetOffset(this.cameraCoordinate, coordinate);

            if (Math.Sqrt((east * east) + (north * north)) < SmallestMoveInMeters)
            {
                return this.cameraBearing;
            }

            this.cameraCoordinate = coordinate;

            return ((Math.Atan2(east, north) * 180 / Math.PI) + 360) % 360;
        }
    }
}
