// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Blazor.Models.Brokers.MapLibres;
using TerraMap.Rendering.MapLibre.Styles;

namespace TerraMap.Blazor.Brokers.MapLibres
{
    internal partial class MapLibreBroker
    {
        private const double MaximumNativeZoom = 24;

        public ValueTask UpdateCameraAsync(
            MapCamera mapCamera,
            CameraTransition cameraTransition,
            CancellationToken cancellationToken = default)
        {
            return this.map.InvokeVoidAsync(
                "updateCamera",
                cancellationToken,
                CreateWebCamera(mapCamera),
                cameraTransition.Type.ToString(),
                cameraTransition.Duration.TotalMilliseconds);
        }

        public async ValueTask<MapCamera> SelectCameraAsync(CancellationToken cancellationToken = default) =>
            CreateMapCamera(await this.map.InvokeAsync<WebCamera>("selectCamera", cancellationToken));

        public ValueTask<Coordinate> SelectCoordinateAsync(
            ScreenPoint screenPoint,
            CancellationToken cancellationToken = default)
        {
            return this.map.InvokeAsync<Coordinate>(
                "selectCoordinate",
                cancellationToken,
                screenPoint.X,
                screenPoint.Y);
        }

        private static MapCamera CreateMapCamera(WebCamera webCamera)
        {
            return new MapCamera
            {
                Center = new Coordinate
                {
                    Latitude = webCamera.Latitude,
                    Longitude = webCamera.Longitude
                },

                Zoom = ZoomScale.FromNative(webCamera.Zoom),
                Bearing = (webCamera.Bearing % 360 + 360) % 360,
                Pitch = webCamera.Pitch
            };
        }

        private static WebCamera CreateWebCamera(MapCamera mapCamera)
        {
            return new WebCamera
            {
                Latitude = mapCamera.Center.Latitude,
                Longitude = mapCamera.Center.Longitude,
                Zoom = ZoomScale.ToNative(mapCamera.Zoom),
                Bearing = mapCamera.Bearing,
                Pitch = mapCamera.Pitch
            };
        }
    }
}
