// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Services.Foundations.OptimizedRoutes.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.OptimizedRoutes
{
    public partial class OptimizedRouteServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfOptimizedRouteRequestIsNullAndLogItAsync()
        {
            // given
            OptimizedRouteRequest nullOptimizedRouteRequest = null;

            var nullOptimizedRouteRequestException =
                new NullOptimizedRouteRequestException(
                    message: "Optimized route request is null.");

            var expectedOptimizedRouteValidationException =
                new OptimizedRouteValidationException(
                    message: "Optimized route validation error occurred, fix the errors and try again.",
                    innerException: nullOptimizedRouteRequestException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.optimizedRouteService.RetrieveOptimizedRouteAsync(
                    nullOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            OptimizedRouteValidationException actualOptimizedRouteValidationException =
                await Assert.ThrowsAsync<OptimizedRouteValidationException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualOptimizedRouteValidationException.Should().BeEquivalentTo(
                expectedOptimizedRouteValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOptimizedRouteValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
