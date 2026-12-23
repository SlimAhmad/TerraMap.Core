// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Models.Services.Foundations.Routes.Exceptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Foundations.Routes
{
    public partial class RouteServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRouteRequestIsNullAndLogItAsync()
        {
            // given
            RouteRequest nullRouteRequest = null;

            var nullRouteRequestException =
                new NullRouteRequestException(
                    message: "Route request is null.");

            var expectedRouteValidationException =
                new RouteValidationException(
                    message: "Route validation error occurred, fix the errors and try again.",
                    innerException: nullRouteRequestException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.routeService.RetrieveRoutesAsync(
                    nullRouteRequest,
                    TestContext.Current.CancellationToken);

            RouteValidationException actualRouteValidationException =
                await Assert.ThrowsAsync<RouteValidationException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualRouteValidationException.Should().BeEquivalentTo(
                expectedRouteValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
