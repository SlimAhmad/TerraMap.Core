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
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxRouteMatrices.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxRouteMatrices
{
    public partial class MapboxRouteMatrixServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRequestIsNullAndLogItAsync()
        {
            // given
            RouteMatrixRequest nullRouteMatrixRequest = null;

            var nullMapboxRouteMatrixRequestException =
                new NullMapboxRouteMatrixRequestException(
                    message: "Mapbox route matrix request is null.");

            var expectedMapboxRouteMatrixValidationException =
                new MapboxRouteMatrixValidationException(
                    message: "Mapbox route matrix validation error occurred, fix the errors and try again.",
                    innerException: nullMapboxRouteMatrixRequestException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.mapboxRouteMatrixService.RetrieveRouteMatrixAsync(
                    nullRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            MapboxRouteMatrixValidationException actualMapboxRouteMatrixValidationException =
                await Assert.ThrowsAsync<MapboxRouteMatrixValidationException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualMapboxRouteMatrixValidationException.Should().BeEquivalentTo(
                expectedMapboxRouteMatrixValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxRouteMatrixValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
