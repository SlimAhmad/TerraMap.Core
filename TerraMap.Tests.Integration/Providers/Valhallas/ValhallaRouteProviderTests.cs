// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Valhalla;
using TerraMap.Providers.Valhalla.Models.Configurations;
using TerraMap.Tests.Integration.Brokers;

namespace TerraMap.Tests.Integration.Providers.Valhallas
{
    [Collection(nameof(MapServerCollection))]
    public class ValhallaRouteProviderTests
    {
        private readonly ValhallaConfiguration valhallaConfiguration;

        public ValhallaRouteProviderTests(MapServerBroker mapServerBroker)
        {
            this.valhallaConfiguration = new ValhallaConfiguration();
            this.valhallaConfiguration.ServerUrl = mapServerBroker.ValhallaUrl;
        }

        [Theory]
        [InlineData(RouteProfile.Driving)]
        [InlineData(RouteProfile.Cycling)]
        [InlineData(RouteProfile.Walking)]
        [InlineData(RouteProfile.Trucking)]
        public async Task ShouldGetRoutesFromValhallaAsync(RouteProfile routeProfile)
        {
            // given
            using var valhallaRouteProvider = new ValhallaRouteProvider(this.valhallaConfiguration);

            var routeRequest = new RouteRequest
            {
                Waypoints = [CreateCoordinate(row: 0, column: 0.25), CreateCoordinate(row: 2, column: 3.25)],
                Profile = routeProfile,
                IsAlternativesIncluded = true,
                Language = "fr-FR"
            };

            // when
            List<Route> actualRoutes = await valhallaRouteProvider.GetRoutesAsync(
                routeRequest,
                TestContext.Current.CancellationToken);

            // then
            actualRoutes.Should().NotBeEmpty();
            actualRoutes[0].DistanceInMeters.Should().BeInRange(1000, 1150);
            List<RouteStep> actualSteps = actualRoutes[0].Legs.Single().Steps;
            actualSteps[0].ManeuverType.Should().Be(RouteManeuverType.Depart);
            actualSteps[^1].Instruction.Should().StartWith("Vous êtes arrivé");
        }

        [Theory]
        [InlineData(2.5, 3, true)]
        [InlineData(3.5, 3, false)]
        [InlineData(2.5, 12, false)]
        public async Task ShouldKeepTruckAwayFromLowBridgeAsync(
            double heightInMeters,
            double weightInTonnes,
            bool isBridgeExpected)
        {
            // given
            using var valhallaRouteProvider = new ValhallaRouteProvider(this.valhallaConfiguration);
            double row = OsmFileBroker.LowBridgeStreetRow - 0.25;
            string bridgeStreetName = OsmFileBroker.GetStreetName(OsmFileBroker.LowBridgeStreetRow);

            var routeRequest = new RouteRequest
            {
                Waypoints = [CreateCoordinate(row, column: 1), CreateCoordinate(row, column: 4)],
                Profile = RouteProfile.Trucking,
                Vehicle = new RouteVehicle { HeightInMeters = heightInMeters, WeightInTonnes = weightInTonnes }
            };

            // when
            List<Route> actualRoutes = await valhallaRouteProvider.GetRoutesAsync(
                routeRequest,
                TestContext.Current.CancellationToken);

            // then
            bool isBridgeUsed = actualRoutes.Single().Legs.Single().Steps.Any(step =>
                step.RoadName == bridgeStreetName);

            isBridgeUsed.Should().Be(isBridgeExpected);
        }

        [Theory]
        [InlineData(2.5, 3, true)]
        [InlineData(3.5, 3, false)]
        [InlineData(2.5, 12, false)]
        public async Task ShouldGetRouteMatrixOfTruckFromValhallaAsync(
            double heightInMeters,
            double weightInTonnes,
            bool isBridgeExpected)
        {
            // given
            using var valhallaRouteMatrixProvider = new ValhallaRouteMatrixProvider(this.valhallaConfiguration);
            double row = OsmFileBroker.LowBridgeStreetRow - 0.25;

            var routeMatrixRequest = new RouteMatrixRequest
            {
                Origins = [CreateCoordinate(row, column: 1)],

                Destinations =
                [
                    CreateCoordinate(row, column: 1),
                    CreateCoordinate(row, column: 4)
                ],

                Profile = RouteProfile.Trucking,
                Vehicle = new RouteVehicle { HeightInMeters = heightInMeters, WeightInTonnes = weightInTonnes }
            };

            // when
            RouteMatrix actualRouteMatrix = await valhallaRouteMatrixProvider.GetRouteMatrixAsync(
                routeMatrixRequest,
                TestContext.Current.CancellationToken);

            // then
            actualRouteMatrix.Cells.Should().HaveCount(2);
            actualRouteMatrix.Cells[0].Duration.Should().Be(TimeSpan.Zero);
            RouteMatrixCell actualCell = actualRouteMatrix.Cells[1];
            actualCell.DestinationIndex.Should().Be(1);
            actualCell.Duration.Should().BePositive();
            bool isBridgeUsed = actualCell.DistanceInMeters < 850;
            isBridgeUsed.Should().Be(isBridgeExpected);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task ShouldGetOptimizedRouteFromValhallaAsync(bool isRoundTrip)
        {
            // given
            using var valhallaOptimizedRouteProvider = new ValhallaOptimizedRouteProvider(this.valhallaConfiguration);

            // On a crossing, Valhalla gives odd travel times, so the stops are beside them.
            var optimizedRouteRequest = new OptimizedRouteRequest
            {
                Stops =
                [
                    CreateCoordinate(row: 0, column: 0.25),
                    CreateCoordinate(row: 0, column: 3.25),
                    CreateCoordinate(row: 0, column: 1.25),
                    CreateCoordinate(row: 0, column: 4.25)
                ],

                Profile = RouteProfile.Driving,
                IsRoundTrip = isRoundTrip
            };

            // when
            OptimizedRoute actualOptimizedRoute = await valhallaOptimizedRouteProvider.GetOptimizedRouteAsync(
                optimizedRouteRequest,
                TestContext.Current.CancellationToken);

            // then
            int expectedLegCount = isRoundTrip ? 4 : 3;
            double expectedBlockCount = isRoundTrip ? 8 : 4;
            Route actualRoute = actualOptimizedRoute.Route;
            actualRoute.Legs.Should().HaveCount(expectedLegCount);
            actualRoute.DistanceInMeters.Should().BeApproximately(expectedBlockCount * 219, precision: 60);

            if (isRoundTrip)
            {
                actualOptimizedRoute.StopIndexes[0].Should().Be(0);
                actualOptimizedRoute.StopIndexes.Should().BeEquivalentTo([0, 1, 2, 3]);
            }
            else
            {
                actualOptimizedRoute.StopIndexes.Should().Equal(0, 2, 1, 3);
            }
        }

        [Fact]
        public async Task ShouldGetNoRoutesIfWaypointIsFarFromRoadsAsync()
        {
            // given
            using var valhallaRouteProvider = new ValhallaRouteProvider(this.valhallaConfiguration);

            var routeRequest = new RouteRequest
            {
                Waypoints =
                [
                    CreateCoordinate(row: 0, column: 0),
                    new Coordinate { Latitude = 50, Longitude = 10 }
                ],

                Profile = RouteProfile.Driving
            };

            // when
            List<Route> actualRoutes = await valhallaRouteProvider.GetRoutesAsync(
                routeRequest,
                TestContext.Current.CancellationToken);

            // then
            actualRoutes.Should().BeEmpty();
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
