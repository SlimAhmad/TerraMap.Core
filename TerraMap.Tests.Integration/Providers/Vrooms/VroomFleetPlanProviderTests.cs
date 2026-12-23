// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Vroom;
using TerraMap.Providers.Vroom.Models.Configurations;
using TerraMap.Providers.Vroom.Models.Providers.Exceptions;
using TerraMap.Tests.Integration.Brokers;

namespace TerraMap.Tests.Integration.Providers.Vrooms
{
    [Collection(nameof(MapServerCollection))]
    public class VroomFleetPlanProviderTests
    {
        private static readonly DateTimeOffset morning = new DateTimeOffset(
            year: 2026,
            month: 12,
            day: 23,
            hour: 8,
            minute: 0,
            second: 0,
            offset: TimeSpan.FromHours(1));

        private readonly VroomConfiguration vroomConfiguration;

        public VroomFleetPlanProviderTests(MapServerBroker mapServerBroker)
        {
            this.vroomConfiguration = new VroomConfiguration();
            this.vroomConfiguration.ServerUrl = mapServerBroker.VroomUrl;
        }

        [Fact]
        public async Task ShouldGetFleetPlanFromVroomAsync()
        {
            // given
            using var vroomFleetPlanProvider = new VroomFleetPlanProvider(this.vroomConfiguration);

            var fleetPlanRequest = new FleetPlanRequest
            {
                Vehicles =
                [
                    CreateFleetVehicle(id: "van", capacity: 2),
                    CreateFleetVehicle(id: "cold van", capacity: 1, "cold")
                ],

                Jobs =
                [
                    CreateDelivery(id: "bread", row: 1, column: 1),
                    CreateDelivery(id: "books", row: 1, column: 2),
                    CreateDelivery(id: "milk", row: 4, column: 4, "cold"),
                    CreateDelivery(id: "piano", row: 2, column: 2, "crane")
                ]
            };

            DateTimeOffset opening = morning.AddHours(2);

            fleetPlanRequest.Jobs[2].Delivery.TimeWindows =
                [new TimeWindow { Start = opening, End = opening.AddHours(1) }];

            // when
            FleetPlan actualFleetPlan = await vroomFleetPlanProvider.GetFleetPlanAsync(
                fleetPlanRequest,
                TestContext.Current.CancellationToken);

            // then
            actualFleetPlan.UnassignedJobIds.Should().Equal("piano");
            GetJobIds(actualFleetPlan, vehicleId: "van").Should().BeEquivalentTo("bread", "books");
            GetJobIds(actualFleetPlan, vehicleId: "cold van").Should().Equal("milk");
            FleetRoute actualFleetRoute = GetFleetRoute(actualFleetPlan, vehicleId: "cold van");
            actualFleetRoute.DistanceInMeters.Should().BeInRange(3400, 3600);
            actualFleetRoute.Duration.Should().BePositive();
            actualFleetRoute.Path.Coordinates.Should().HaveCountGreaterThan(2);
            actualFleetRoute.Path.Coordinates[0].Latitude.Should().BeApproximately(10, precision: 0.0001);
            actualFleetRoute.Path.Coordinates[0].Longitude.Should().BeApproximately(10, precision: 0.0001);
            FleetRouteStop actualDelivery = actualFleetRoute.Stops[1];
            (actualDelivery.ArrivesAt + actualDelivery.WaitingDuration).Should().BeOnOrAfter(opening);
            actualDelivery.ServiceDuration.Should().Be(TimeSpan.FromMinutes(5));
        }

        [Fact]
        public async Task ShouldPickUpBeforeDeliveringAsync()
        {
            // given
            using var vroomFleetPlanProvider = new VroomFleetPlanProvider(this.vroomConfiguration);

            var fleetJob = new FleetJob
            {
                Id = "errand",
                Pickup = CreateFleetStop(row: 5, column: 5),
                Delivery = CreateFleetStop(row: 1, column: 1),
                Amounts = [1]
            };

            var fleetPlanRequest = new FleetPlanRequest
            {
                Vehicles = [CreateFleetVehicle(id: "van", capacity: 1)],
                Jobs = [fleetJob]
            };

            // when
            FleetPlan actualFleetPlan = await vroomFleetPlanProvider.GetFleetPlanAsync(
                fleetPlanRequest,
                TestContext.Current.CancellationToken);

            // then
            actualFleetPlan.UnassignedJobIds.Should().BeEmpty();

            actualFleetPlan.Routes.Single().Stops.Select(stop => stop.Type).Should().Equal(
                FleetRouteStopType.Start,
                FleetRouteStopType.Pickup,
                FleetRouteStopType.Delivery,
                FleetRouteStopType.End);
        }

        [Fact]
        public async Task ShouldPlanBreakInItsTimeWindowAsync()
        {
            // given
            using var vroomFleetPlanProvider = new VroomFleetPlanProvider(this.vroomConfiguration);
            FleetVehicle van = CreateFleetVehicle(id: "van", capacity: 2);
            DateTimeOffset noon = morning.AddHours(4);
            DateTimeOffset latestBreakStart = noon.AddMinutes(15);

            van.Breaks =
            [
                new FleetBreak
                {
                    Duration = TimeSpan.FromMinutes(30),
                    TimeWindows = [new TimeWindow { Start = noon, End = latestBreakStart }]
                }
            ];

            var fleetPlanRequest = new FleetPlanRequest
            {
                Vehicles = [van],

                Jobs =
                [
                    CreateDelivery(id: "bread", row: 1, column: 1),
                    CreateDelivery(id: "books", row: 1, column: 2)
                ]
            };

            // The van is still busy with the first delivery just before noon, and has the second one after it.
            fleetPlanRequest.Jobs[0].Delivery.TimeWindows =
                [new TimeWindow { Start = noon.AddMinutes(-30), End = noon.AddMinutes(-20) }];

            fleetPlanRequest.Jobs[1].Delivery.TimeWindows =
                [new TimeWindow { Start = noon.AddMinutes(10), End = noon.AddHours(1) }];

            // when
            FleetPlan actualFleetPlan = await vroomFleetPlanProvider.GetFleetPlanAsync(
                fleetPlanRequest,
                TestContext.Current.CancellationToken);

            // then
            actualFleetPlan.UnassignedJobIds.Should().BeEmpty();
            List<FleetRouteStop> actualStops = actualFleetPlan.Routes.Single().Stops;
            FleetRouteStop actualBreak = actualStops.Single(stop => stop.Type is FleetRouteStopType.Break);
            DateTimeOffset actualBreakStart = actualBreak.ArrivesAt + actualBreak.WaitingDuration;
            actualBreakStart.Should().BeOnOrAfter(noon).And.BeOnOrBefore(latestBreakStart);
            actualBreak.ServiceDuration.Should().Be(TimeSpan.FromMinutes(30));
            actualBreak.Location.Should().BeNull();
            FleetRouteStop actualLastDelivery = actualStops.Single(stop => stop.JobId == "books");

            (actualLastDelivery.ArrivesAt + actualLastDelivery.WaitingDuration)
                .Should().BeOnOrAfter(actualBreakStart.AddMinutes(30));
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionIfVroomRejectsAsync()
        {
            // given
            using var vroomFleetPlanProvider = new VroomFleetPlanProvider(this.vroomConfiguration);

            var fleetPlanRequest = new FleetPlanRequest
            {
                Vehicles = [CreateFleetVehicle(id: "van", capacity: 1)],
                Jobs = [CreateDelivery(id: "bread", row: 1, column: 1)]
            };

            fleetPlanRequest.Jobs[0].Priority = 101;

            // when
            ValueTask<FleetPlan> getFleetPlanTask = vroomFleetPlanProvider.GetFleetPlanAsync(
                fleetPlanRequest,
                TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<VroomFleetPlanProviderValidationException>(getFleetPlanTask.AsTask);
        }

        private static FleetRoute GetFleetRoute(FleetPlan fleetPlan, string vehicleId) =>
            fleetPlan.Routes.Single(fleetRoute => fleetRoute.VehicleId == vehicleId);

        private static IEnumerable<string> GetJobIds(FleetPlan fleetPlan, string vehicleId)
        {
            return GetFleetRoute(fleetPlan, vehicleId).Stops
                .Where(stop => stop.JobId is not null)
                    .Select(stop => stop.JobId);
        }

        private static FleetVehicle CreateFleetVehicle(string id, int capacity, params string[] skills)
        {
            return new FleetVehicle
            {
                Id = id,
                Start = CreateCoordinate(row: 0, column: 0),
                End = CreateCoordinate(row: 0, column: 0),
                Profile = RouteProfile.Driving,
                WorkingHours = new TimeWindow { Start = morning, End = morning.AddHours(8) },
                Capacities = [capacity],
                Skills = [.. skills]
            };
        }

        private static FleetJob CreateDelivery(string id, double row, double column, params string[] skills)
        {
            return new FleetJob
            {
                Id = id,
                Delivery = CreateFleetStop(row, column),
                Amounts = [1],
                Skills = [.. skills]
            };
        }

        private static FleetStop CreateFleetStop(double row, double column)
        {
            return new FleetStop
            {
                Location = CreateCoordinate(row, column),
                ServiceDuration = TimeSpan.FromMinutes(5)
            };
        }

        private static Coordinate CreateCoordinate(double row, double column)
        {
            return new Coordinate
            {
                Latitude = OsmFileBroker.GetLatitude(row),
                Longitude = OsmFileBroker.GetLongitude(column)
            };
        }
    }
}
