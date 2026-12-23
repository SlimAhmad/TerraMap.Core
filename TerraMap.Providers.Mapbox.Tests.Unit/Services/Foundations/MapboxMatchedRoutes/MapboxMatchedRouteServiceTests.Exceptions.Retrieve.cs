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
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxMatchedRoutes.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxMatchedRoutes
{
    public partial class MapboxMatchedRouteServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfServerRejectsAndLogItAsync()
        {
            // given
            MatchedRouteRequest someMatchedRouteRequest = CreateMatchedRouteRequest();

            var mapboxMatchResponse = new MapboxMatchResponse
            {
                Code = "InvalidInput",
                Message = GetRandomString()
            };

            var rejectedMapboxMatchedRouteException =
                new RejectedMapboxMatchedRouteException(
                    message: "Mapbox matched route request was rejected by the server: " +
                        $"InvalidInput {mapboxMatchResponse.Message}");

            var expectedMapboxMatchedRouteDependencyValidationException =
                new MapboxMatchedRouteDependencyValidationException(
                    message: "Mapbox matched route dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedMapboxMatchedRouteException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetMatchResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ReturnsAsync(mapboxMatchResponse);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.mapboxMatchedRouteService.RetrieveMatchedRoutesAsync(
                    someMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            MapboxMatchedRouteDependencyValidationException actualMapboxMatchedRouteDependencyValidationException =
                await Assert.ThrowsAsync<MapboxMatchedRouteDependencyValidationException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualMapboxMatchedRouteDependencyValidationException.Should().BeEquivalentTo(
                expectedMapboxMatchedRouteDependencyValidationException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetMatchResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxMatchedRouteDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
