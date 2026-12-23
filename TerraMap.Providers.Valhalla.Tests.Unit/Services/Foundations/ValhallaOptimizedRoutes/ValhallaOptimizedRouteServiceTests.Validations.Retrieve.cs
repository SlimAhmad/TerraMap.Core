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
using TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaOptimizedRoutes.Exceptions;

namespace TerraMap.Providers.Valhalla.Tests.Unit.Services.Foundations.ValhallaOptimizedRoutes
{
    public partial class ValhallaOptimizedRouteServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRequestIsNullAndLogItAsync()
        {
            // given
            OptimizedRouteRequest nullOptimizedRouteRequest = null;

            var nullValhallaOptimizedRouteRequestException =
                new NullValhallaOptimizedRouteRequestException(
                    message: "Valhalla optimized route request is null.");

            var expectedValhallaOptimizedRouteValidationException =
                new ValhallaOptimizedRouteValidationException(
                    message: "Valhalla optimized route validation error occurred, fix the errors and try again.",
                    innerException: nullValhallaOptimizedRouteRequestException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.valhallaOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    nullOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            ValhallaOptimizedRouteValidationException actualValhallaOptimizedRouteValidationException =
                await Assert.ThrowsAsync<ValhallaOptimizedRouteValidationException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualValhallaOptimizedRouteValidationException.Should().BeEquivalentTo(
                expectedValhallaOptimizedRouteValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedValhallaOptimizedRouteValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
