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
using TerraMap.Providers.Osrm.Models.Brokers.Osrms;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmOptimizedRoutes.Exceptions;

namespace TerraMap.Providers.Osrm.Tests.Unit.Services.Foundations.OsrmOptimizedRoutes
{
    public partial class OsrmOptimizedRouteServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfServerRejectsAndLogItAsync()
        {
            // given
            OptimizedRouteRequest someOptimizedRouteRequest = CreateOptimizedRouteRequest();

            var osrmTripResponse = new OsrmTripResponse
            {
                Code = "TooBig",
                Message = GetRandomString()
            };

            var rejectedOsrmOptimizedRouteException =
                new RejectedOsrmOptimizedRouteException(
                    message: "OSRM optimized route request was rejected by the server: " +
                        $"TooBig {osrmTripResponse.Message}");

            var expectedOsrmOptimizedRouteDependencyValidationException =
                new OsrmOptimizedRouteDependencyValidationException(
                    message: "OSRM optimized route dependency validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: rejectedOsrmOptimizedRouteException);

            this.osrmBrokerMock.Setup(broker =>
                broker.GetTripResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<CancellationToken>()))
                    .ReturnsAsync(osrmTripResponse);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.osrmOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            OsrmOptimizedRouteDependencyValidationException actualOsrmOptimizedRouteDependencyValidationException =
                await Assert.ThrowsAsync<OsrmOptimizedRouteDependencyValidationException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualOsrmOptimizedRouteDependencyValidationException.Should().BeEquivalentTo(
                expectedOsrmOptimizedRouteDependencyValidationException);

            this.osrmBrokerMock.Verify(broker =>
                broker.GetTripResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOsrmOptimizedRouteDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
