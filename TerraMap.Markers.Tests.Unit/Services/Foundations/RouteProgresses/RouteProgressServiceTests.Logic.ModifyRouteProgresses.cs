// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Markers.Models.Routes;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.RouteProgresses
{
    public partial class RouteProgressServiceTests
    {
        [Theory]
        [InlineData(0, 0.01, 0, 0.25)]
        [InlineData(0.25, 0.012, 0.0003, 0.3)]
        [InlineData(0.25, 0.03, 0, 0.75)]
        [InlineData(0.5, 0.05, 0, 0.5)]
        [InlineData(0.5, 0.0402, 0, 1)]
        public async Task ShouldModifyRouteProgressesAsync(
            double travelledFraction,
            double longitude,
            double latitude,
            double expectedFraction)
        {
            // given
            List<MarkerAnnotation> inputMarkers = CreateMarkers(longitude, latitude);
            bool hasProgress = expectedFraction != travelledFraction;
            SetupRouteProgress(travelledFraction);

            // when
            List<RouteProgress> actualRouteProgresses = await this.routeProgressService.ModifyRouteProgressesAsync(
                inputMarkers,
                TestContext.Current.CancellationToken);

            // then
            actualRouteProgresses.Should().HaveCount(hasProgress ? 1 : 0);
            VerifyRouteProgressRead();

            foreach (RouteProgress actualRouteProgress in actualRouteProgresses)
            {
                actualRouteProgress.Route.Should().BeEquivalentTo(CreateMarkerRoute());

                actualRouteProgress.TravelledFraction.Should().BeApproximately(
                    expectedFraction,
                    precision: 0.0001);

                actualRouteProgress.TravelledDistanceInMeters.Should().BeApproximately(
                    expectedFraction * SegmentLengthInMeters * 4,
                    precision: 0.5);

                this.routeProgressBrokerMock.Verify(broker =>
                    broker.InsertOrUpdateRouteProgressAsync(actualRouteProgress),
                        Times.Once);
            }

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldNotMoveRouteProgressBackAsync()
        {
            // given
            List<MarkerAnnotation> inputMarkers = CreateMarkers(longitude: 0.0199);
            SetupRouteProgress(travelledFraction: 0.5);

            // when
            List<RouteProgress> actualRouteProgresses = await this.routeProgressService.ModifyRouteProgressesAsync(
                inputMarkers,
                TestContext.Current.CancellationToken);

            // then
            actualRouteProgresses.Should().BeEmpty();
            VerifyRouteProgressRead();
            VerifyNoOtherCalls();
        }

        /// <summary>
        /// The route goes east and comes back on the same road, so every place on it is there twice.
        /// </summary>
        [Fact]
        public async Task ShouldStayOnTheWayOutIfRouteComesBackOnSameRoadAsync()
        {
            // given
            MarkerRoute markerRoute = CreateMarkerRoute();
            markerRoute.Coordinates[3] = CreateCoordinate(latitude: 0, longitude: 0.01);
            markerRoute.Coordinates[4] = CreateCoordinate(latitude: 0, longitude: 0);
            List<MarkerAnnotation> inputMarkers = CreateMarkers(longitude: 0.002);
            SetupRouteProgress(travelledFraction: 0, markerRoute);

            // when
            List<RouteProgress> actualRouteProgresses = await this.routeProgressService.ModifyRouteProgressesAsync(
                inputMarkers,
                TestContext.Current.CancellationToken);

            // then
            actualRouteProgresses[0].TravelledFraction.Should().BeApproximately(
                expectedValue: 0.05,
                precision: 0.0001);
        }

        [Fact]
        public async Task ShouldIgnoreMarkersWithoutRouteAsync()
        {
            // given
            List<MarkerAnnotation> inputMarkers = CreateMarkers(longitude: 0.01);

            // when
            List<RouteProgress> actualRouteProgresses = await this.routeProgressService.ModifyRouteProgressesAsync(
                inputMarkers,
                TestContext.Current.CancellationToken);

            // then
            actualRouteProgresses.Should().BeEmpty();
            VerifyRouteProgressRead();
            VerifyNoOtherCalls();
        }
    }
}
