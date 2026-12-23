// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Blazor;
using TerraMap.Samples.Logistics.Brokers.Deliveries;
using TerraMap.Samples.Logistics.Models.Deliveries;
using TerraMap.Views.Services.Views.MapViews;

namespace TerraMap.Samples.Logistics.Views.Pages
{
    /// <summary>
    /// Shows which van brings which parcels, in what order and when.
    /// </summary>
    public partial class DeliveriesPage : ComponentBase, IAsyncDisposable
    {
        private const int MaximumVanCount = 4;
        private static readonly string[] colors = ["#1565C0", "#C2410C", "#2E7D32", "#7B1FA2"];
        private readonly List<Delivery> deliveries = MonacoDeliveries.CreateDeliveries();
        private readonly CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
        private IWebMapRenderer webMapRenderer;
        private IMapViewService mapViewService;
        private MapCamera mapCamera;
        private FleetPlan fleetPlan;
        private int vanCount = 3;
        private bool isPlanning = true;
        private string status = "Loading the map";

        [Inject]
        public DeliveryBroker DeliveryBroker { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        public async ValueTask DisposeAsync()
        {
            await this.cancellationTokenSource.CancelAsync();
            this.cancellationTokenSource.Dispose();
            await this.webMapRenderer.DisposeAsync();
        }

        protected override void OnInitialized()
        {
            this.mapCamera = new MapCamera
            {
                Center = new Coordinate { Latitude = 43.736, Longitude = 7.423 },
                Zoom = 14
            };

            this.webMapRenderer = DeliveryBroker.CreateWebMapRenderer(JSRuntime);
            this.mapViewService = DeliveryBroker.CreateMapViewService();
        }

        private async Task AddDeliveriesAsync()
        {
            await ShowOnMapAsync();
            await this.webMapRenderer.AddOrUpdateLayerAsync(DeliveryLayers.CreateRouteLayer());
            await this.webMapRenderer.AddOrUpdateLayerAsync(DeliveryLayers.CreateStopLayer());
            await PlanAsync();
        }

        private async Task PlanAsync()
        {
            this.isPlanning = true;
            this.status = "Planning";

            try
            {
                this.fleetPlan = await DeliveryBroker.GetFleetPlanAsync(
                    MonacoDeliveries.Depot,
                    this.deliveries,
                    this.vanCount,
                    this.cancellationTokenSource.Token);

                await ShowOnMapAsync();
                int plannedCount = this.deliveries.Count - this.fleetPlan.UnassignedJobIds.Count;
                this.status = $"{plannedCount} of {this.deliveries.Count} deliveries planned.";
            }
            catch (OperationCanceledException)
            { }
            catch (Exception exception)
            {
                ShowFailure(exception);
            }

            this.isPlanning = false;
        }

        private async Task ShowOnMapAsync()
        {
            await this.webMapRenderer.AddOrUpdateSourceAsync(
                DeliveryLayers.CreateRouteSource(this.fleetPlan, GetColor),
                this.cancellationTokenSource.Token);

            await this.webMapRenderer.AddOrUpdateSourceAsync(
                DeliveryLayers.CreateStopSource(
                    MonacoDeliveries.Depot,
                    this.deliveries,
                    this.fleetPlan,
                    GetColor),
                this.cancellationTokenSource.Token);
        }

        private static string GetColor(string vehicleId)
        {
            int vanNumber = int.Parse(vehicleId.Split(' ')[^1], CultureInfo.InvariantCulture);

            return colors[(vanNumber - 1) % colors.Length];
        }

        private static IEnumerable<FleetRouteStop> GetStops(FleetRoute fleetRoute) =>
            fleetRoute.Stops.Where(stop => stop.Type is FleetRouteStopType.Delivery or FleetRouteStopType.Break);

        private static string GetName(FleetRouteStop fleetRouteStop) =>
            fleetRouteStop.Type is FleetRouteStopType.Break ? "Break" : fleetRouteStop.JobId;

        private static string GetServiceTime(FleetRouteStop fleetRouteStop) =>
            FormatTime(fleetRouteStop.ArrivesAt + fleetRouteStop.WaitingDuration);

        private static string Describe(FleetRoute fleetRoute)
        {
            string kilometers = (fleetRoute.DistanceInMeters / 1000).ToString("0.0", CultureInfo.InvariantCulture);
            string start = FormatTime(fleetRoute.Stops[0].ArrivesAt);
            string end = FormatTime(fleetRoute.Stops[^1].ArrivesAt);

            return $"{kilometers} km, {start} to {end}";
        }

        private static string FormatTime(DateTimeOffset time) =>
            time.ToString("HH:mm", CultureInfo.InvariantCulture);

        private void ShowFailure(Exception exception) =>
            this.status = (exception.InnerException ?? exception).Message;
    }
}
