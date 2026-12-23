// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Android.Views.Animations;
using Com.Mapbox.Common;
using Com.Mapbox.Geojson;
using Com.Mapbox.Maps;
using Com.Mapbox.Maps.Plugins.Animation;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Styles;

namespace TerraMap.Rendering.Mapbox.Android.Brokers.Mapboxes
{
    internal partial class MapboxBroker
    {
        private ICancelable cameraAnimation;

        public async ValueTask UpdateCameraAsync(
            MapCamera mapCamera,
            CameraTransition cameraTransition,
            CancellationToken cancellationToken = default)
        {
            CameraOptions cameraOptions = CreateCameraOptions(mapCamera);

            MapAnimationOptions animationOptions = CreateAnimationOptions(cameraTransition);

            await RunAsync(map =>
            {
                this.cameraAnimation?.Cancel();

                switch (cameraTransition.Type)
                {
                    case CameraTransitionType.Ease:
                    case CameraTransitionType.Linear:
                        this.cameraAnimation = CameraAnimationsUtils.EaseTo(map, cameraOptions, animationOptions);
                        break;

                    case CameraTransitionType.Fly:
                        this.cameraAnimation = CameraAnimationsUtils.FlyTo(map, cameraOptions, animationOptions);
                        break;

                    default:
                        map.SetCamera(cameraOptions);
                        break;
                }
            },
            cancellationToken);
        }

        public ValueTask<MapCamera> SelectCameraAsync(CancellationToken cancellationToken = default) =>
            RunAsync(map => CreateMapCamera(map.CameraState), cancellationToken);

        public ValueTask<Coordinate> SelectCoordinateAsync(
            ScreenPoint screenPoint,
            CancellationToken cancellationToken = default)
        {
            return RunAsync(
                map => CreateCoordinate(map.CoordinateForPixel(CreateScreenCoordinate(screenPoint))),
                cancellationToken);
        }

        public ValueTask<ScreenPoint> SelectScreenPointAsync(
            Coordinate coordinate,
            CancellationToken cancellationToken = default)
        {
            // PixelForCoordinate returns -1 for places outside the view, and this method doesn't.
            return RunAsync(
                map => CreateScreenPoint(map.PixelsForCoordinates([CreatePoint(coordinate)])[0]),
                cancellationToken);
        }

        private ScreenPoint CreateScreenPoint(ScreenCoordinate screenCoordinate) =>
            new ScreenPoint(screenCoordinate.GetX() / this.density, screenCoordinate.GetY() / this.density);

        private ScreenCoordinate CreateScreenCoordinate(ScreenPoint screenPoint) =>
            new ScreenCoordinate(screenPoint.X * this.density, screenPoint.Y * this.density);

        private EdgeInsets CreateEdgeInsets(MapPadding mapPadding)
        {
            return new EdgeInsets(
                top: mapPadding.Top * this.density,
                left: mapPadding.Left * this.density,
                bottom: mapPadding.Bottom * this.density,
                right: mapPadding.Right * this.density);
        }

        private static MapAnimationOptions CreateAnimationOptions(CameraTransition cameraTransition)
        {
            MapAnimationOptions.Builder builder = new MapAnimationOptions.Builder()
                .Duration((long)cameraTransition.Duration.TotalMilliseconds);

            return cameraTransition.Type is CameraTransitionType.Linear
                ? builder.Interpolator(new LinearInterpolator()).Build()
                : builder.Build();
        }

        private static CameraOptions CreateCameraOptions(MapCamera mapCamera, EdgeInsets edgeInsets = null)
        {
            return new CameraOptions.Builder()
                .Center(CreatePoint(mapCamera.Center))
                    .Zoom(CreateNumber(ZoomScale.ToNative(mapCamera.Zoom)))
                        .Bearing(CreateNumber(mapCamera.Bearing))
                            .Pitch(CreateNumber(mapCamera.Pitch))
                                .Padding(edgeInsets)
                                    .Build();
        }

        private static CameraBoundsOptions CreateBoundsOptions(CameraConstraints cameraConstraints)
        {
            double maximumZoom = Math.Min(ZoomScale.ToNative(cameraConstraints.MaximumZoom), MaximumNativeZoom);

            return new CameraBoundsOptions.Builder()
                .Bounds(CreateNativeBounds(cameraConstraints.Bounds))
                    .MinZoom(CreateNumber(Math.Max(ZoomScale.ToNative(cameraConstraints.MinimumZoom), 0)))
                        .MaxZoom(CreateNumber(maximumZoom))
                            .MaxPitch(CreateNumber(cameraConstraints.MaximumPitch))
                                .Build();
        }

        private static Com.Mapbox.Maps.CoordinateBounds CreateNativeBounds(
            Abstractions.Geometries.CoordinateBounds coordinateBounds)
        {
            return coordinateBounds is null
                ? null
                : new Com.Mapbox.Maps.CoordinateBounds(
                    Point.FromLngLat(coordinateBounds.West, coordinateBounds.South),
                    Point.FromLngLat(coordinateBounds.East, coordinateBounds.North));
        }

        private static MapCamera CreateMapCamera(CameraState cameraState)
        {
            return new MapCamera
            {
                Center = CreateCoordinate(cameraState.Center),
                Zoom = ZoomScale.FromNative(cameraState.Zoom),
                Bearing = (cameraState.Bearing % 360 + 360) % 360,
                Pitch = cameraState.Pitch
            };
        }

        private static Coordinate CreateCoordinate(Point point)
        {
            return new Coordinate
            {
                Latitude = point.Latitude(),
                Longitude = point.Longitude()
            };
        }

        private static Point CreatePoint(Coordinate coordinate) =>
            Point.FromLngLat(coordinate.Longitude, coordinate.Latitude);

        private static Java.Lang.Double CreateNumber(double number) =>
            Java.Lang.Double.ValueOf(number);
    }
}
