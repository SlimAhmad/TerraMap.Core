// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Services.Foundations.MatchedRoutes.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.MatchedRoutes
{
    public partial class MatchedRouteServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfMatchedRouteRequestIsNullAndLogItAsync()
        {
            // given
            MatchedRouteRequest nullMatchedRouteRequest = null;

            var nullMatchedRouteRequestException =
                new NullMatchedRouteRequestException(
                    message: "Matched route request is null.");

            var expectedMatchedRouteValidationException =
                new MatchedRouteValidationException(
                    message: "Matched route validation error occurred, fix the errors and try again.",
                    innerException: nullMatchedRouteRequestException);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.matchedRouteService.RetrieveMatchedRoutesAsync(
                    nullMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            MatchedRouteValidationException actualMatchedRouteValidationException =
                await Assert.ThrowsAsync<MatchedRouteValidationException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualMatchedRouteValidationException.Should().BeEquivalentTo(
                expectedMatchedRouteValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMatchedRouteValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
