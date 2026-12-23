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

        // Mapbox shows the lanes of a road from zoom 18. It hides the names of the streets ahead when
        // the pitch comes close to 60.
        private const double DrivingZoomIn3D = 18;
        private const double DrivingPitchIn3D = 50;
        private volatile bool isMapMoved;
        private bool isDrivingIn3D;
        private bool isNight;

        public bool Is3DSupported =>
            this.mapRenderer.Capabilities.IsPitchSupported;

        public bool IsNightSupported =>
            this.mapRenderer is IAdjustableMapRenderer;

        /// <summary>
        /// Shows the map in the light of the night, or of the day.
        /// </summary>
        public async ValueTask ShowNightAsync(bool isNight)
        {
            this.isNight = isNight;
            await ShowStyleOptionsAsync();
        }

        private double CurrentDrivingZoom =>
            this.isDrivingIn3D ? DrivingZoomIn3D : DrivingZoom;

        private async ValueTask ShowStyleOptionsAsync()
        {
            if (this.mapRenderer is not IAdjustableMapRenderer adjustableMapRenderer)
            {
                return;
            }

            var mapStyleOptions = new MapStyleOptions
            {
                Light = this.isNight ? MapLightType.Night : MapLightType.Day,
                AreFacadesShown = this.isDrivingIn3D,
                AreLanesShown = this.isDrivingIn3D
            };

            await adjustableMapRenderer.SetStyleOptionsAsync(mapStyleOptions);
        }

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
                Zoom = CurrentDrivingZoom,
                Pitch = this.isDrivingIn3D ? DrivingPitchIn3D : 0,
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
