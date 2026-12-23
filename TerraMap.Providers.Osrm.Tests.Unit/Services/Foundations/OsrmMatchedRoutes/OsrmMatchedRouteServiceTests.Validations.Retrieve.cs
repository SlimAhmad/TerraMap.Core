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
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmMatchedRoutes.Exceptions;

namespace TerraMap.Providers.Osrm.Tests.Unit.Services.Foundations.OsrmMatchedRoutes
{
    public partial class OsrmMatchedRouteServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRequestIsNullAndLogItAsync()
        {
            // given
            MatchedRouteRequest nullMatchedRouteRequest = null;

            var nullOsrmMatchedRouteRequestException =
                new NullOsrmMatchedRouteRequestException(
                    message: "OSRM matched route request is null.");

            var expectedOsrmMatchedRouteValidationException =
                new OsrmMatchedRouteValidationException(
                    message: "OSRM matched route validation error occurred, fix the errors and try again.",
                    innerException: nullOsrmMatchedRouteRequestException);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.osrmMatchedRouteService.RetrieveMatchedRoutesAsync(
                    nullMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            OsrmMatchedRouteValidationException actualOsrmMatchedRouteValidationException =
                await Assert.ThrowsAsync<OsrmMatchedRouteValidationException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualOsrmMatchedRouteValidationException.Should().BeEquivalentTo(
                expectedOsrmMatchedRouteValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOsrmMatchedRouteValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
