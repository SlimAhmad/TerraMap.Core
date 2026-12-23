// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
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
using TerraMap.Samples.Blazor.Brokers.Maps;
using TerraMap.Samples.Blazor.Models.Routes;
using TerraMap.Views.Services.Views.MapViews;

namespace TerraMap.Samples.Blazor.Views.Pages
{
    /// <summary>
    /// Shows many cars that drive at the same time. A real app gets their positions from its server.
    /// </summary>
    public partial class CarsPage : ComponentBase, IAsyncDisposable
    {
        private const double MetersPerSecond = 30;
        private const int CarsPerRoute = 4;
        private static readonly TimeSpan positionInterval = TimeSpan.FromSeconds(1);

        private static readonly List<RoutePath> routePaths =
            LagosRoutes.RoundTrips.Select(coordinates => new RoutePath(coordinates)).ToList();

        private readonly CancellationTokenSource drivingCancellationTokenSource = new CancellationTokenSource();
        private IWebMapRenderer webMapRenderer;
        private IMapViewService mapViewService;
        private MarkerClient markerClient;
        private MapCamera mapCamera;
        private string mapSourceId;
        private string tappedCarId;
        private string status = "Tap a car.";
        private Task drivingTask = Task.CompletedTask;

        [Inject]
        public MapBroker MapBroker { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        [Inject]
        public IWebHostEnvironment WebHostEnvironment { get; set; }

        public async ValueTask DisposeAsync()
        {
            await this.drivingCancellationTokenSource.CancelAsync();
            await this.drivingTask;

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
                Center = new Coordinate { Latitude = 6.468, Longitude = 3.412 },
                Zoom = 12.5
            };

            this.webMapRenderer = MapBroker.CreateWebMapRenderer(JSRuntime);
            this.webMapRenderer.FeatureTapped += OnFeatureTapped;
            this.mapViewService = MapBroker.CreateMapViewService(MapBroker.StreetSourceId);
            this.mapSourceId = MapBroker.StyleUrl is null ? MapBroker.StreetSourceId : null;
        }

        private async Task AddCarsAsync()
        {
            byte[] car = await File.ReadAllBytesAsync(Path.Combine(WebHostEnvironment.WebRootPath, "car.png"));
            await this.webMapRenderer.AddOrUpdateImageAsync(SampleLayers.CreateCarImage(car));
            this.markerClient = new MarkerClient(this.webMapRenderer);
            this.drivingTask = DriveAsync(this.drivingCancellationTokenSource.Token);
        }

        private async Task DriveAsync(CancellationToken cancellationToken)
        {
            using var positionTimer = new PeriodicTimer(positionInterval);
            double drivenDistance = 0;

            try
            {
                do
                {
                    await this.markerClient.AddOrModifyMarkersAsync(
                        CreateCars(drivenDistance),
                        cancellationToken);

                    drivenDistance += MetersPerSecond * positionInterval.TotalSeconds;
                }
                while (await positionTimer.WaitForNextTickAsync(cancellationToken));
            }
            catch (OperationCanceledException)
            { }
            catch (Exception exception)
            {
                ShowFailure(exception);
                await InvokeAsync(StateHasChanged);
            }
        }

        private static List<MarkerAnnotation> CreateCars(double drivenDistance)
        {
            var cars = new List<MarkerAnnotation>();

            foreach (RoutePath routePath in routePaths)
            {
                for (int index = 0; index < CarsPerRoute; index++)
                {
                    double startDistance = routePath.Length * index / CarsPerRoute;

                    cars.Add(new MarkerAnnotation
                    {
                        Id = $"Car {cars.Count + 1}",
                        Coordinate = routePath.GetCoordinate((startDistance + drivenDistance) % routePath.Length),
                        ImageId = SampleLayers.CarImageId
                    });
                }
            }

            return cars;
        }

        private void OnFeatureTapped(object sender, MapFeatureTappedEventArgs arguments)
        {
            InvokeAsync(() =>
            {
                this.tappedCarId = arguments.FeatureId;
                StateHasChanged();
            });
        }

        private void CloseCar() =>
            this.tappedCarId = null;

        private void ShowFailure(Exception exception) =>
            this.status = (exception.InnerException ?? exception).Message;
    }
}
