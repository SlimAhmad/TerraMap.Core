// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxOptimizedRoutes.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxOptimizedRoutes
{
    public partial class MapboxOptimizedRouteServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfServerRejectsAndLogItAsync()
        {
            // given
            OptimizedRouteRequest someOptimizedRouteRequest = CreateOptimizedRouteRequest();

            var mapboxTripResponse = new MapboxTripResponse
            {
                Code = "InvalidInput",
                Message = GetRandomString()
            };

            var rejectedMapboxOptimizedRouteException =
                new RejectedMapboxOptimizedRouteException(
                    message: "Mapbox optimized route request was rejected by the server: " +
                        $"InvalidInput {mapboxTripResponse.Message}");

            var expectedMapboxOptimizedRouteDependencyValidationException =
                new MapboxOptimizedRouteDependencyValidationException(
                    message: "Mapbox optimized route dependency validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: rejectedMapboxOptimizedRouteException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetTripResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ReturnsAsync(mapboxTripResponse);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.mapboxOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            MapboxOptimizedRouteDependencyValidationException actualMapboxOptimizedRouteDependencyValidationException =
                await Assert.ThrowsAsync<MapboxOptimizedRouteDependencyValidationException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualMapboxOptimizedRouteDependencyValidationException.Should().BeEquivalentTo(
                expectedMapboxOptimizedRouteDependencyValidationException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetTripResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxOptimizedRouteDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
