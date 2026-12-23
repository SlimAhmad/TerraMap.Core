// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxRouteMatrices.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxRouteMatrices
{
    public partial class MapboxRouteMatrixServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfServerRejectsAndLogItAsync()
        {
            // given
            RouteMatrixRequest someRouteMatrixRequest = CreateRouteMatrixRequest();

            var mapboxTableResponse = new MapboxTableResponse
            {
                Code = "InvalidInput",
                Message = GetRandomString()
            };

            var rejectedMapboxRouteMatrixException =
                new RejectedMapboxRouteMatrixException(
                    message: "Mapbox route matrix request was rejected by the server: " +
                        $"InvalidInput {mapboxTableResponse.Message}");

            var expectedMapboxRouteMatrixDependencyValidationException =
                new MapboxRouteMatrixDependencyValidationException(
                    message: "Mapbox route matrix dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedMapboxRouteMatrixException);

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetTableResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                    .ReturnsAsync(mapboxTableResponse);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.mapboxRouteMatrixService.RetrieveRouteMatrixAsync(
                    someRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            MapboxRouteMatrixDependencyValidationException actualMapboxRouteMatrixDependencyValidationException =
                await Assert.ThrowsAsync<MapboxRouteMatrixDependencyValidationException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualMapboxRouteMatrixDependencyValidationException.Should().BeEquivalentTo(
                expectedMapboxRouteMatrixDependencyValidationException);

            this.mapboxBrokerMock.Verify(broker =>
                broker.GetTableResponseAsync(
                    It.IsAny<RouteProfile>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxRouteMatrixDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
