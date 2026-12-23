// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxRoutes.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxRoutes
{
    public partial class MapboxRouteServiceTests
    {
        public static TheoryData<RouteRequest, string, string> InvalidRequests()
        {
            return new TheoryData<RouteRequest, string, string>
            {
                {
                    new RouteRequest(),
                    nameof(RouteRequest.Waypoints),
                    "Coordinates are required"
                },
                {
                    new RouteRequest { Waypoints = [null] },
                    nameof(RouteRequest.Waypoints),
                    "Coordinates are required"
                }
            };
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRequestIsNullAndLogItAsync()
        {
            // given
            RouteRequest nullRouteRequest = null;

            var nullMapboxRouteRequestException =
                new NullMapboxRouteRequestException(
                    message: "Mapbox route request is null.");

            var expectedMapboxRouteValidationException =
                new MapboxRouteValidationException(
                    message: "Mapbox route validation error occurred, fix the errors and try again.",
                    innerException: nullMapboxRouteRequestException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.mapboxRouteService.RetrieveRoutesAsync(
                    nullRouteRequest,
                    TestContext.Current.CancellationToken);

            MapboxRouteValidationException actualMapboxRouteValidationException =
                await Assert.ThrowsAsync<MapboxRouteValidationException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualMapboxRouteValidationException.Should().BeEquivalentTo(
                expectedMapboxRouteValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxRouteValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(InvalidRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRequestIsInvalidAndLogItAsync(
            RouteRequest invalidRouteRequest,
            string invalidParameter,
            string expectedMessage)
        {
            // given
            var invalidMapboxRouteRequestException =
                new InvalidMapboxRouteRequestException(
                    message: "Mapbox route request is invalid, fix the errors and try again.");

            invalidMapboxRouteRequestException.AddData(
                key: invalidParameter,
                values: expectedMessage);

            var expectedMapboxRouteValidationException =
                new MapboxRouteValidationException(
                    message: "Mapbox route validation error occurred, fix the errors and try again.",
                    innerException: invalidMapboxRouteRequestException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.mapboxRouteService.RetrieveRoutesAsync(
                    invalidRouteRequest,
                    TestContext.Current.CancellationToken);

            MapboxRouteValidationException actualMapboxRouteValidationException =
                await Assert.ThrowsAsync<MapboxRouteValidationException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualMapboxRouteValidationException.Should().BeEquivalentTo(
                expectedMapboxRouteValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxRouteValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
