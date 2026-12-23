// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Routes;
using TerraMap.Blazor;
using TerraMap.Blazor.Models.Renderers;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Providers.OpenStreetMap;
using TerraMap.Providers.OpenStreetMap.Models.Configurations;
using TerraMap.Providers.Vroom;
using TerraMap.Providers.Vroom.Models.Configurations;
using TerraMap.Samples.Logistics.Models.Deliveries;
using TerraMap.Views;
using TerraMap.Views.Services.Views.MapViews;

namespace TerraMap.Samples.Logistics.Brokers.Deliveries
{
    /// <summary>
    /// Plans the deliveries of the sample with VROOM, and creates the map that shows them. Mapbox
    /// draws the map if TERRAMAP_MAPBOX_TOKEN is set, and OpenStreetMap's tiles are used otherwise.
    /// </summary>
    public sealed class DeliveryBroker : IAsyncDisposable
    {
        private const string TileSourceId = "streets";
        private const string ColdSkill = "cold";
        private const int ParcelsPerVan = 28;
        private const int WorkingHourCount = 9;
        private static readonly TimeSpan serviceDuration = TimeSpan.FromMinutes(5);
        private static readonly TimeSpan breakDuration = TimeSpan.FromMinutes(30);

        private static readonly string mapboxAccessToken =
            Environment.GetEnvironmentVariable("TERRAMAP_MAPBOX_TOKEN");

        private readonly OpenStreetMapTileProvider tileProvider;
        private readonly VroomFleetPlanProvider fleetPlanProvider;
        private readonly TerraMapClient terraMapClient;

        public DeliveryBroker()
        {
            this.tileProvider = CreateTileProvider();
            this.fleetPlanProvider = CreateFleetPlanProvider();

            this.terraMapClient = new TerraMapClient(new TerraMapConfiguration
            {
                TileProvider = this.tileProvider,
                FleetPlanProvider = this.fleetPlanProvider
            });
        }

        /// <summary>
        /// Gets the tile source of the map, or null if Mapbox draws the map.
        /// </summary>
        public string MapSourceId => mapboxAccessToken is null ? TileSourceId : null;

        public IMapViewService CreateMapViewService() =>
            this.terraMapClient.CreateMapViewService();

        public IWebMapRenderer CreateWebMapRenderer(IJSRuntime jsRuntime)
        {
            if (mapboxAccessToken is not null)
            {
                var mapboxWebMapRendererConfiguration = new MapboxWebMapRendererConfiguration
                {
                    AccessToken = mapboxAccessToken,
                    StyleUrl = "mapbox://styles/mapbox/standard"
                };

                return new MapboxWebMapRenderer(mapboxWebMapRendererConfiguration, jsRuntime);
            }

            var mapLibreWebMapRendererConfiguration = new MapLibreWebMapRendererConfiguration();
            mapLibreWebMapRendererConfiguration.TerraMapClients[TileSourceId] = this.terraMapClient;

            return new MapLibreWebMapRenderer(mapLibreWebMapRendererConfiguration, jsRuntime);
        }

        /// <summary>
        /// Finds which van brings which parcels, in what order and when. Every second van is
        /// refrigerated.
        /// </summary>
        public async ValueTask<FleetPlan> GetFleetPlanAsync(
            Coordinate depot,
            List<Delivery> deliveries,
            int vanCount,
            CancellationToken cancellationToken = default)
        {
            DateTimeOffset midnight = DateTimeOffset.Now.Date.AddDays(1);

            var fleetPlanRequest = new FleetPlanRequest
            {
                Vehicles = Enumerable.Range(start: 1, vanCount)
                    .Select(vanNumber => CreateFleetVehicle(depot, vanNumber, midnight))
                        .ToList(),

                Jobs = deliveries.Select(delivery => CreateFleetJob(delivery, midnight)).ToList()
            };

            return await this.terraMapClient.FleetPlanClient.RetrieveFleetPlanAsync(
                fleetPlanRequest,
                cancellationToken);
        }

        public async ValueTask DisposeAsync()
        {
            await this.terraMapClient.DisposeAsync();
            this.fleetPlanProvider.Dispose();
            this.tileProvider.Dispose();
        }

        private static FleetVehicle CreateFleetVehicle(Coordinate depot, int vanNumber, DateTimeOffset midnight)
        {
            DateTimeOffset start = midnight.AddHours(8);

            return new FleetVehicle
            {
                Id = $"Van {vanNumber}",
                Start = depot,
                End = depot,
                Profile = RouteProfile.Driving,
                WorkingHours = new TimeWindow { Start = start, End = start.AddHours(WorkingHourCount) },

                // Each driver rests for half an hour that starts between 12:00 and 13:00.
                Breaks =
                [
                    new FleetBreak
                    {
                        Duration = breakDuration,
                        TimeWindows = [new TimeWindow { Start = start.AddHours(4), End = start.AddHours(5) }]
                    }
                ],

                Capacities = [ParcelsPerVan],
                Skills = vanNumber % 2 is 0 ? [ColdSkill] : null
            };
        }

        private static FleetJob CreateFleetJob(Delivery delivery, DateTimeOffset midnight)
        {
            var fleetStop = new FleetStop
            {
                Location = delivery.Location,
                ServiceDuration = serviceDuration
            };

            if (delivery.OpeningHour is int openingHour)
            {
                DateTimeOffset opening = midnight.AddHours(openingHour);
                fleetStop.TimeWindows = [new TimeWindow { Start = opening, End = opening.AddHours(1) }];
            }

            return new FleetJob
            {
                Id = delivery.Name,
                Delivery = fleetStop,
                Amounts = [delivery.ParcelCount],
                Skills = delivery.IsCold ? [ColdSkill] : null
            };
        }

        private static OpenStreetMapTileProvider CreateTileProvider()
        {
            var openStreetMapConfiguration = new OpenStreetMapConfiguration();

            openStreetMapConfiguration.UserAgent =
                "TerraMapSample/0.1 (+https://github.com/SlimAhmad/TerraMap.Core)";

            string tileUrlTemplate = Environment.GetEnvironmentVariable("TERRAMAP_TILE_URL");

            if (string.IsNullOrWhiteSpace(tileUrlTemplate) is false)
            {
                openStreetMapConfiguration.TileUrlTemplate = tileUrlTemplate;
            }

            return new OpenStreetMapTileProvider(openStreetMapConfiguration);
        }

        private static VroomFleetPlanProvider CreateFleetPlanProvider()
        {
            var vroomConfiguration = new VroomConfiguration();
            vroomConfiguration.ServerUrl = Environment.GetEnvironmentVariable("VROOM_URL");

            return new VroomFleetPlanProvider(vroomConfiguration);
        }
    }
}
