// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Hosting;
using Microsoft.JSInterop;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Blazor;
using TerraMap.Markers.Clients.Markers;
using TerraMap.Markers.Models.Cameras;
using TerraMap.Markers.Models.Routes;
using TerraMap.Samples.Blazor.Brokers.Maps;
using TerraMap.Samples.Blazor.Brokers.Rides;
using TerraMap.Samples.Blazor.Models.Rides;
using TerraMap.Samples.Blazor.Models.Routes;
using TerraMap.Samples.Blazor.Views.Pages;
using TerraMap.Views.Services.Views.MapViews;

namespace TerraMap.Samples.Blazor.Views.Components
{
    /// <summary>
    /// Shows the ride as the rider or the driver sees it. Each one has its own map and its own
    /// marker client, and both get the same positions.
    /// </summary>
    public partial class RideMap : ComponentBase, IAsyncDisposable
    {
        private const string CarId = "car";
        private const double DriverPitch = 45;

        // Mapbox shows the lanes of a road from zoom 18. It hides the names of the streets ahead when
        // the pitch comes close to 60.
        private const double ZoomIn3D = 18;
        private const double PitchIn3D = 50;
        private IWebMapRenderer webMapRenderer;
        private IMapViewService mapViewService;
        private MarkerClient markerClient;
        private MapCamera mapCamera;
        private string mapSourceId;
        private RideStage? rideStage;
        private RidePosition waitingRidePosition;
        private bool isShowingPositions;
        private bool isFollowing = true;
        private bool isShownIn3D;
        private MapLightType shownLight;
        private string status = "Waiting for the car";

        [Parameter]
        public bool IsDriver { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the map looks at the car from close by, with
        /// buildings, trees and lanes if the map has them.
        /// </summary>
        [Parameter]
        public bool IsIn3D { get; set; }

        [Parameter]
        public MapLightType Light { get; set; }

        [Inject]
        public MapBroker MapBroker { get; set; }

        [Inject]
        public RideBroker RideBroker { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        [Inject]
        public IWebHostEnvironment WebHostEnvironment { get; set; }

        public async ValueTask DisposeAsync()
        {
            RideBroker.PositionChanged -= OnPositionChanged;

            if (this.markerClient is not null)
            {
                await this.markerClient.DisposeAsync();
            }

            await this.webMapRenderer.DisposeAsync();
        }

        protected override void OnInitialized()
        {
            this.mapCamera = new MapCamera
            {
                Center = new Coordinate { Latitude = 6.440, Longitude = 3.411 },
                Zoom = 13
            };

            this.webMapRenderer = MapBroker.CreateWebMapRenderer(JSRuntime);
            this.mapViewService = MapBroker.CreateMapViewService(MapBroker.StreetSourceId);
            this.mapSourceId = MapBroker.StyleUrl is null ? MapBroker.StreetSourceId : null;
        }

        protected override async Task OnParametersSetAsync()
        {
            bool isViewChanged = IsIn3D != this.isShownIn3D;

            // The map shows the choices itself once it's ready.
            if (this.markerClient is null || (isViewChanged is false && Light == this.shownLight))
            {
                return;
            }

            await ShowStyleOptionsAsync();

            if (isViewChanged)
            {
                await FollowCarAsync();
                await ShowRouteAsync();
            }
        }

        private async Task AddRideAsync()
        {
            byte[] car = await File.ReadAllBytesAsync(Path.Combine(WebHostEnvironment.WebRootPath, "car.png"));
            await this.webMapRenderer.AddOrUpdateImageAsync(SampleLayers.CreateCarImage(car));
            await this.webMapRenderer.AddOrUpdateSourceAsync(SampleLayers.CreateRideSource());
            await this.webMapRenderer.AddOrUpdateLayerAsync(SampleLayers.CreateStopLayer());
            this.markerClient = new MarkerClient(this.webMapRenderer);
            this.markerClient.FollowingStopped += OnFollowingStopped;
            await ShowStyleOptionsAsync();
            await FollowCarAsync();
            RideBroker.PositionChanged += OnPositionChanged;
        }

        private async Task ShowStyleOptionsAsync()
        {
            this.isShownIn3D = IsIn3D;
            this.shownLight = Light;

            if (this.webMapRenderer is not IAdjustableMapRenderer adjustableMapRenderer)
            {
                return;
            }

            var mapStyleOptions = new MapStyleOptions
            {
                Light = Light,
                AreFacadesShown = IsIn3D,
                AreLanesShown = IsIn3D
            };

            try
            {
                await adjustableMapRenderer.SetStyleOptionsAsync(mapStyleOptions);
            }
            catch (Exception exception)
            {
                ShowFailure(exception);
            }
        }

        /// <summary>
        /// The driver looks ahead along the road, and the rider sees the streets with north up.
        /// </summary>
        private async Task FollowCarAsync()
        {
            var markerCamera = new MarkerCamera
            {
                MarkerId = CarId,
                Zoom = IsIn3D ? ZoomIn3D : 16,
                Pitch = GetPitch(),
                IsHeadingUp = IsDriver
            };

            try
            {
                await this.markerClient.FollowMarkerAsync(markerCamera);
                this.isFollowing = true;
            }
            catch (Exception exception)
            {
                ShowFailure(exception);
            }
        }

        private double GetPitch()
        {
            if (IsIn3D)
            {
                return PitchIn3D;
            }

            return IsDriver ? DriverPitch : 0;
        }

        // The user moved the map, so the button to follow the car again appears.
        private void OnFollowingStopped(object sender, EventArgs arguments)
        {
            InvokeAsync(() =>
            {
                this.isFollowing = false;
                StateHasChanged();
            });
        }

        private void OnPositionChanged(object sender, RidePosition ridePosition) =>
            InvokeAsync(() => ShowNewestPositionsAsync(ridePosition));

        /// <summary>
        /// Shows one position at a time. On a slow connection the map may need longer than the time to the
        /// next position, and then only the newest one counts.
        /// </summary>
        private async Task ShowNewestPositionsAsync(RidePosition ridePosition)
        {
            this.waitingRidePosition = ridePosition;

            if (this.isShowingPositions)
            {
                return;
            }

            this.isShowingPositions = true;

            while (this.waitingRidePosition is not null)
            {
                RidePosition newestRidePosition = this.waitingRidePosition;
                this.waitingRidePosition = null;
                await ShowPositionAsync(newestRidePosition);
            }

            this.isShowingPositions = false;
        }

        private async Task ShowPositionAsync(RidePosition ridePosition)
        {
            var car = new MarkerAnnotation
            {
                Id = CarId,
                Coordinate = ridePosition.Coordinate,
                ImageId = SampleLayers.CarImageId
            };

            try
            {
                bool isNewStage = ridePosition.Stage != this.rideStage;

                if (isNewStage && ridePosition.Stage is RideStage.DriverOnTheWay)
                {
                    // The next ride starts elsewhere, and the car must not glide there.
                    await this.markerClient.RemoveMarkerByIdAsync(CarId);
                }

                await this.markerClient.AddOrModifyMarkersAsync([car]);

                if (isNewStage && ridePosition.Stage is not RideStage.Arrived)
                {
                    await this.markerClient.AddOrModifyRouteAsync(CreateRoute(ridePosition.Stage));
                }

                ShowStage(ridePosition.Stage);
            }
            catch (Exception exception)
            {
                ShowFailure(exception);
            }

            StateHasChanged();
        }

        // The road looks wider from close by, so the route gets a wider line.
        private async Task ShowRouteAsync()
        {
            if (this.rideStage is null or RideStage.Arrived)
            {
                return;
            }

            try
            {
                await this.markerClient.AddOrModifyRouteAsync(CreateRoute(this.rideStage.Value));
            }
            catch (Exception exception)
            {
                ShowFailure(exception);
            }
        }

        // A real app gets the route from its route provider, for example OSRM.
        private MarkerRoute CreateRoute(RideStage rideStage)
        {
            return new MarkerRoute
            {
                MarkerId = CarId,
                IsOnGround = true,
                Width = IsIn3D ? 10 : 6,

                Coordinates = rideStage is RideStage.DriverOnTheWay
                    ? LagosRoutes.Pickup
                    : LagosRoutes.Trip
            };
        }

        private void ShowStage(RideStage newRideStage)
        {
            this.rideStage = newRideStage;

            this.status = (newRideStage, IsDriver) switch
            {
                (RideStage.DriverOnTheWay, true) => "Drive to the rider",
                (RideStage.DriverOnTheWay, false) => "Your driver is on the way",
                (RideStage.OnTheTrip, true) => "Drive to the destination",
                (RideStage.OnTheTrip, false) => "You are on your way",
                _ => "Arrived"
            };
        }

        private void ShowFailure(Exception exception) =>
            this.status = (exception.InnerException ?? exception).Message;
    }
}
