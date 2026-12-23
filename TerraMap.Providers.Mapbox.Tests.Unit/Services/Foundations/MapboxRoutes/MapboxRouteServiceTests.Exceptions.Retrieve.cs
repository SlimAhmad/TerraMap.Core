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
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxRoutes.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxRoutes
{
    public partial class MapboxRouteServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfServerRejectsAndLogItAsync()
        {
            // given
            RouteRequest someRouteRequest = CreateRouteRequest();

            var mapboxRouteResponse = new MapboxRouteResponse
            {
                Code = "InvalidInput",
                Message = GetRandomString()
            };

            var rejectedMapboxRouteException =
                new RejectedMapboxRouteException(
                    message: "Mapbox route request was rejected by the server: " +
                        $"InvalidInput {mapboxRouteResponse.Message}");

            var expectedMapboxRouteDependencyValidationException =
                new MapboxRouteDependencyValidationException(
                    message: "Mapbox route dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedMapboxRouteException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetRouteResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ReturnsAsync(mapboxRouteResponse);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.mapboxRouteService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            MapboxRouteDependencyValidationException actualMapboxRouteDependencyValidationException =
                await Assert.ThrowsAsync<MapboxRouteDependencyValidationException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualMapboxRouteDependencyValidationException.Should().BeEquivalentTo(
                expectedMapboxRouteDependencyValidationException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetRouteResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxRouteDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
