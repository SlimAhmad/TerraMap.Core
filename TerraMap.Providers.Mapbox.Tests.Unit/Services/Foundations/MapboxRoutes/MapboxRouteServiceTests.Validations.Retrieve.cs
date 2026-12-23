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
    }
}
