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
    }
}
