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
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxMatchedRoutes.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxMatchedRoutes
{
    public partial class MapboxMatchedRouteServiceTests
    {
        public static TheoryData<MatchedRouteRequest, string, string> InvalidRequests()
        {
            const string message = "Points with coordinates are required";

            return new TheoryData<MatchedRouteRequest, string, string>
            {
                { new MatchedRouteRequest(), nameof(MatchedRouteRequest.Points), message },
                {
                    new MatchedRouteRequest { Points = [null] },
                    nameof(MatchedRouteRequest.Points),
                    message
                },
                {
                    new MatchedRouteRequest { Points = [new TracePoint()] },
                    nameof(MatchedRouteRequest.Points),
                    message
                }
            };
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRequestIsNullAndLogItAsync()
        {
            // given
            MatchedRouteRequest nullMatchedRouteRequest = null;

            var nullMapboxMatchedRouteRequestException =
                new NullMapboxMatchedRouteRequestException(
                    message: "Mapbox matched route request is null.");

            var expectedMapboxMatchedRouteValidationException =
                new MapboxMatchedRouteValidationException(
                    message: "Mapbox matched route validation error occurred, fix the errors and try again.",
                    innerException: nullMapboxMatchedRouteRequestException);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.mapboxMatchedRouteService.RetrieveMatchedRoutesAsync(
                    nullMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            MapboxMatchedRouteValidationException actualMapboxMatchedRouteValidationException =
                await Assert.ThrowsAsync<MapboxMatchedRouteValidationException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualMapboxMatchedRouteValidationException.Should().BeEquivalentTo(
                expectedMapboxMatchedRouteValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxMatchedRouteValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(InvalidRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRequestIsInvalidAndLogItAsync(
            MatchedRouteRequest invalidMatchedRouteRequest,
            string invalidParameter,
            string expectedMessage)
        {
            // given
            var invalidMapboxMatchedRouteRequestException =
                new InvalidMapboxMatchedRouteRequestException(
                    message: "Mapbox matched route request is invalid, fix the errors and try again.");

            invalidMapboxMatchedRouteRequestException.AddData(
                key: invalidParameter,
                values: expectedMessage);

            var expectedMapboxMatchedRouteValidationException =
                new MapboxMatchedRouteValidationException(
                    message: "Mapbox matched route validation error occurred, fix the errors and try again.",
                    innerException: invalidMapboxMatchedRouteRequestException);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.mapboxMatchedRouteService.RetrieveMatchedRoutesAsync(
                    invalidMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            MapboxMatchedRouteValidationException actualMapboxMatchedRouteValidationException =
                await Assert.ThrowsAsync<MapboxMatchedRouteValidationException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualMapboxMatchedRouteValidationException.Should().BeEquivalentTo(
                expectedMapboxMatchedRouteValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxMatchedRouteValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
