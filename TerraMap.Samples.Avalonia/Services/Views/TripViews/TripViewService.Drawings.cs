// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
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
        private const double WorldSize = 512;
        private const double VisibleWidth = 290;
        private const double VisibleHeight = 250;
        private const double SearchCardHeight = 130;
        private const double SmallestMoveInMeters = 3;
        private static readonly List<Coordinate> noRoute = new List<Coordinate>();
        private static readonly Coordinate noPlace = null;
        private Coordinate cameraCoordinate;
        private double cameraBearing;

        private async ValueTask AddMapLayersAsync()
        {
            await this.mapRenderer.AddOrUpdateImageAsync(SampleLayers.CreatePinImage());
            await this.mapRenderer.AddOrUpdateImageAsync(TripLayers.CreateCarImage());
            await ShowRouteAsync(noRoute);
            await ShowStartAsync(noPlace);
            await ShowDestinationAsync(noPlace);
            await this.mapRenderer.AddOrUpdateLayerAsync(TripLayers.CreateRouteLayer());
            await this.mapRenderer.AddOrUpdateLayerAsync(TripLayers.CreateStartLayer());
            await this.mapRenderer.AddOrUpdateLayerAsync(TripLayers.CreateDestinationLayer());
        }

        private ValueTask ShowRouteAsync(List<Coordinate> path) =>
            this.mapRenderer.AddOrUpdateSourceAsync(TripLayers.CreateRouteSource(path));

        private ValueTask ShowStartAsync(Coordinate coordinate) =>
            this.mapRenderer.AddOrUpdateSourceAsync(TripLayers.CreateStartSource(coordinate));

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

        // The search card covers the top of the map, so the route goes below it.
        private async ValueTask ShowWholeRouteAsync(List<Coordinate> path)
        {
            double west = GetWorldX(path.Min(coordinate => coordinate.Longitude));
            double east = GetWorldX(path.Max(coordinate => coordinate.Longitude));
            double north = GetWorldY(path.Max(coordinate => coordinate.Latitude));
            double south = GetWorldY(path.Min(coordinate => coordinate.Latitude));

            double scale = Math.Min(
                VisibleWidth / Math.Max(east - west, double.Epsilon),
                VisibleHeight / Math.Max(south - north, double.Epsilon));

            double zoom = Math.Clamp(Math.Log2(scale / WorldSize), min: 1, max: ChoosingZoom);
            double cardOffset = SearchCardHeight / 2 / (WorldSize * Math.Pow(2, zoom));

            var center = new Coordinate
            {
                Latitude = GetLatitude(((north + south) / 2) - cardOffset),
                Longitude = ((west + east) / 2 * 360) - 180
            };

            await ShowCameraAsync(center, zoom, bearing: 0);
        }

        private static double GetWorldX(double longitude) =>
            (longitude + 180) / 360;

        private static double GetWorldY(double latitude) =>
            (1 - (Math.Asinh(Math.Tan(latitude * Math.PI / 180)) / Math.PI)) / 2;

        private static double GetLatitude(double worldY) =>
            Math.Atan(Math.Sinh(Math.PI * (1 - (2 * worldY)))) * 180 / Math.PI;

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
