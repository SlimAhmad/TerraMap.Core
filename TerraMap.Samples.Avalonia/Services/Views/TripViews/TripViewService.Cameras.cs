// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Markers.Models.Cameras;

namespace TerraMap.Samples.Avalonia.Services.Views.TripViews
{
    public sealed partial class TripViewService
    {
        private const double DrivingZoom = 17;
        private volatile bool isMapMoved;

        /// <summary>
        /// Lets the map follow the car again after the user has moved it.
        /// </summary>
        public async ValueTask FollowAgainAsync()
        {
            await FollowCarAsync();
            ShowTrip(Trip.Stage, Trip.Title, Trip.Detail);
        }

        private async ValueTask FollowCarAsync()
        {
            this.isMapMoved = false;

            var markerCamera = new MarkerCamera
            {
                MarkerId = CarId,
                Zoom = DrivingZoom,
                IsHeadingUp = true
            };

            await this.markerClient.FollowMarkerAsync(markerCamera);
        }

        // The user moved the map, so the button to follow the car again becomes usable.
        private void OnFollowingStopped(object sender, EventArgs eventArgs)
        {
            this.isMapMoved = true;
            ShowTrip(Trip.Stage, Trip.Title, Trip.Detail);
        }

        private async ValueTask ShowCameraAsync(Coordinate coordinate, double zoom)
        {
            var newCamera = new MapCamera
            {
                Center = coordinate,
                Zoom = zoom
            };

            if (this.mapRenderer.Capabilities.IsCameraAnimationSupported)
            {
                var cameraTransition = new CameraTransition
                {
                    Type = CameraTransitionType.Ease,
                    Duration = locationInterval
                };

                await this.mapRenderer.SetCameraAsync(newCamera, cameraTransition);
            }
            else
            {
                await this.mapRenderer.SetCameraAsync(newCamera);
            }
        }
    }
}
