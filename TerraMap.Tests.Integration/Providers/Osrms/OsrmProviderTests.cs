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
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Osrm;
using TerraMap.Providers.Osrm.Models.Configurations;
using TerraMap.Tests.Integration.Brokers;

namespace TerraMap.Tests.Integration.Providers.Osrms
{
    [Collection(nameof(MapServerCollection))]
    public class OsrmProviderTests
    {
        private readonly OsrmConfiguration osrmConfiguration;

        public OsrmProviderTests(MapServerBroker mapServerBroker)
        {
            this.osrmConfiguration = new OsrmConfiguration();
            this.osrmConfiguration.ServerUrls[RouteProfile.Driving] = mapServerBroker.OsrmUrl;
        }

        [Fact]
        public async Task ShouldGetRoutesFromOsrmAsync()
        {
            // given
            using var osrmRouteProvider = new OsrmRouteProvider(this.osrmConfiguration);

            var routeRequest = new RouteRequest
            {
                Waypoints = [CreateCoordinate(row: 0, column: 0.25), CreateCoordinate(row: 2, column: 3.25)],
                Profile = RouteProfile.Driving,
                IsAlternativesIncluded = true
            };

            // when
            List<Route> actualRoutes = await osrmRouteProvider.GetRoutesAsync(
                routeRequest,
                TestContext.Current.CancellationToken);

            // then
            actualRoutes.Should().NotBeEmpty();
            actualRoutes[0].DistanceInMeters.Should().BeInRange(1000, 1150);
            List<RouteStep> actualSteps = actualRoutes[0].Legs.Single().Steps;
            actualSteps[0].ManeuverType.Should().Be(RouteManeuverType.Depart);
            actualSteps[0].RoadName.Should().Be(OsmFileBroker.GetStreetName(row: 0));
            actualSteps[^1].ManeuverType.Should().Be(RouteManeuverType.Arrive);
        }

        [Fact]
        public async Task ShouldGetRouteMatrixFromOsrmAsync()
        {
            // given
            using var osrmRouteMatrixProvider = new OsrmRouteMatrixProvider(this.osrmConfiguration);

            var routeMatrixRequest = new RouteMatrixRequest
            {
                Origins = [CreateCoordinate(row: 0, column: 0)],
                Destinations = [CreateCoordinate(row: 0, column: 1), CreateCoordinate(row: 5, column: 5)],
                Profile = RouteProfile.Driving
            };

            // when
            RouteMatrix actualRouteMatrix = await osrmRouteMatrixProvider.GetRouteMatrixAsync(
                routeMatrixRequest,
                TestContext.Current.CancellationToken);

            // then
            actualRouteMatrix.Cells.Should().HaveCount(2);
            actualRouteMatrix.Cells[0].DistanceInMeters.Should().BeInRange(210, 225);
            actualRouteMatrix.Cells[1].DistanceInMeters.Should().BeInRange(2150, 2230);
            actualRouteMatrix.Cells[1].Duration.Should().BeGreaterThan(actualRouteMatrix.Cells[0].Duration.Value);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task ShouldGetOptimizedRouteFromOsrmAsync(bool isRoundTrip)
        {
            // given
            using var osrmOptimizedRouteProvider = new OsrmOptimizedRouteProvider(this.osrmConfiguration);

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
            OptimizedRoute actualOptimizedRoute = await osrmOptimizedRouteProvider.GetOptimizedRouteAsync(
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
        public async Task ShouldGetMatchedRoutesFromOsrmAsync()
        {
            // given
            using var osrmMatchedRouteProvider = new OsrmMatchedRouteProvider(this.osrmConfiguration);

            var matchedRouteRequest = new MatchedRouteRequest
            {
                Points =
                [
                    CreateTracePoint(row: 0.02, column: 0.1),
                    CreateTracePoint(row: -0.01, column: 0.9),
                    CreateTracePoint(row: 0.01, column: 1.8)
                ],

                Profile = RouteProfile.Driving
            };

            // when
            List<MatchedRoute> actualMatchedRoutes =
                await osrmMatchedRouteProvider.GetMatchedRoutesAsync(
                    matchedRouteRequest,
                    TestContext.Current.CancellationToken);

            // then
            MatchedRoute actualMatchedRoute = actualMatchedRoutes.Single();
            actualMatchedRoute.Points.Should().HaveCount(3);

            actualMatchedRoute.Points.Should().OnlyContain(point =>
                point.RoadName == OsmFileBroker.GetStreetName(0));
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionIfCallerCancelsAsync()
        {
            // given
            using var osrmRouteProvider = new OsrmRouteProvider(this.osrmConfiguration);
            using var tokenSource = new CancellationTokenSource();

            var routeRequest = new RouteRequest
            {
                Waypoints = [CreateCoordinate(row: 0, column: 0), CreateCoordinate(row: 5, column: 5)],
                Profile = RouteProfile.Driving
            };

            // when
            ValueTask<List<Route>> getRoutesTask =
                osrmRouteProvider.GetRoutesAsync(routeRequest, tokenSource.Token);

            await tokenSource.CancelAsync();

            // then
            await Assert.ThrowsAnyAsync<OperationCanceledException>(getRoutesTask.AsTask);
        }

        private static Coordinate CreateCoordinate(double row, double column)
        {
            return new Coordinate
            {
                Latitude = OsmFileBroker.GetLatitude(row),
                Longitude = OsmFileBroker.GetLongitude(column)
            };
        }

        private static TracePoint CreateTracePoint(double row, double column)
        {
            return new TracePoint
            {
                Coordinate = CreateCoordinate(row, column),
                AccuracyInMeters = 15
            };
        }
    }
}
