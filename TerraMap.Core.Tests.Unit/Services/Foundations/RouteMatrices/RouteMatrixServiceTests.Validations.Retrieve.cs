// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Services.Foundations.RouteMatrices.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.RouteMatrices
{
    public partial class RouteMatrixServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRouteMatrixRequestIsNullAndLogItAsync()
        {
            // given
            RouteMatrixRequest nullRouteMatrixRequest = null;

            var nullRouteMatrixRequestException =
                new NullRouteMatrixRequestException(
                    message: "Route matrix request is null.");

            var expectedRouteMatrixValidationException =
                new RouteMatrixValidationException(
                    message: "Route matrix validation error occurred, fix the errors and try again.",
                    innerException: nullRouteMatrixRequestException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.routeMatrixService.RetrieveRouteMatrixAsync(
                    nullRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            RouteMatrixValidationException actualRouteMatrixValidationException =
                await Assert.ThrowsAsync<RouteMatrixValidationException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualRouteMatrixValidationException.Should().BeEquivalentTo(
                expectedRouteMatrixValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteMatrixValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
