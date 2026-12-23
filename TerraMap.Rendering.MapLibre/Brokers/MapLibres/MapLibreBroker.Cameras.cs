// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Styles;
using Native = Maplibre.NativeFfi;

namespace TerraMap.Rendering.MapLibre.Brokers.MapLibres
{
    internal partial class MapLibreBroker
    {
        public async ValueTask UpdateCameraAsync(MapCamera mapCamera, CameraTransition cameraTransition)
        {
            var cameraUpdate = new Native.CameraUpdate
            {
                Mode = (Native.CameraUpdateMode)cameraTransition.Type,

                Camera = new Native.CameraOptions
                {
                    Center = CreateLatLng(mapCamera.Center.Latitude, mapCamera.Center.Longitude),
                    Zoom = ZoomScale.ToNative(mapCamera.Zoom),
                    Bearing = mapCamera.Bearing,
                    Pitch = mapCamera.Pitch
                },

                Animation = new Native.AnimationOptions
                {
                    DurationMs = cameraTransition.Duration.TotalMilliseconds
                }
            };

            await this.map.UpdateCameraAsync(cameraUpdate);
        }

        public async ValueTask UpdateCameraByPanAsync(double deltaX, double deltaY)
        {
            await this.map.ApplyCameraDeltaAsync(
                new Native.CameraDelta { Offset = new Native.ScreenPoint(deltaX, deltaY) });
        }

        public async ValueTask UpdateCameraByZoomAsync(ScreenPoint screenPoint, double zoomDelta)
        {
            await this.map.ApplyCameraDeltaAsync(
                new Native.CameraDelta
                {
                    Scale = Math.Pow(2, zoomDelta),
                    Anchor = new Native.ScreenPoint(screenPoint.X, screenPoint.Y)
                });
        }

        public async ValueTask UpdateCameraByRotationAsync(ScreenPoint screenPoint, double bearingDelta)
        {
            await this.map.ApplyCameraDeltaAsync(
                new Native.CameraDelta
                {
                    Bearing = bearingDelta,
                    Anchor = new Native.ScreenPoint(screenPoint.X, screenPoint.Y)
                });
        }

        public async ValueTask<MapCamera> SelectCameraAsync()
        {
            Native.CameraQueryResult cameraQueryResult = await this.map.GetCameraAsync();
            Native.Camera camera = cameraQueryResult.Camera;

            return new MapCamera
            {
                Center = CreateCoordinate(camera.Center),
                Zoom = ZoomScale.FromNative(camera.Zoom),
                Bearing = (camera.Bearing % 360 + 360) % 360,
                Pitch = camera.Pitch
            };
        }

        public async ValueTask<Coordinate> SelectCoordinateAsync(ScreenPoint screenPoint)
        {
            Native.LatLng[] coordinates = this.map.LatLngsForPixels(
                view: null,
                points: [new Native.ScreenPoint(screenPoint.X, screenPoint.Y)],
                wrapped: true);

            return CreateCoordinate(coordinates[0]);
        }

        public async ValueTask<ScreenPoint> SelectScreenPointAsync(Coordinate coordinate)
        {
            Native.ScreenPoint[] screenPoints = this.map.PixelsForLatLngs(
                view: null,
                [CreateLatLng(coordinate.Latitude, coordinate.Longitude)]);

            return new ScreenPoint(screenPoints[0].X, screenPoints[0].Y);
        }

        private static Coordinate CreateCoordinate(Native.LatLng latLng)
        {
            return new Coordinate
            {
                Latitude = latLng.Latitude,
                Longitude = Math.IEEERemainder(latLng.Longitude, 360)
            };
        }

        private static Native.LatLng CreateLatLng(double latitude, double longitude) =>
            new Native.LatLng(latitude, longitude);

        private static Native.LatLngBounds? CreateBounds(CoordinateBounds bounds)
        {
            return bounds is null
                ? null
                : new Native.LatLngBounds(
                    Southwest: CreateLatLng(bounds.South, bounds.West),
                    Northeast: CreateLatLng(bounds.North, bounds.East));
        }
    }
}
