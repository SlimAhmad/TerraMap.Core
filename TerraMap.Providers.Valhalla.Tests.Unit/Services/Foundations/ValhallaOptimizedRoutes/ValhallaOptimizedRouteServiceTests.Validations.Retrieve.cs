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
        public static TheoryData<OptimizedRouteRequest, string, string> InvalidRequests()
        {
            const string message = "Coordinates are required";

            return new TheoryData<OptimizedRouteRequest, string, string>
            {
                { new OptimizedRouteRequest(), nameof(OptimizedRouteRequest.Stops), message },
                { new OptimizedRouteRequest { Stops = [] }, nameof(OptimizedRouteRequest.Stops), message },
                { new OptimizedRouteRequest { Stops = [null] }, nameof(OptimizedRouteRequest.Stops), message }
            };
        }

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

        [Theory]
        [MemberData(nameof(InvalidRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRequestIsInvalidAndLogItAsync(
            OptimizedRouteRequest invalidOptimizedRouteRequest,
            string invalidParameter,
            string expectedMessage)
        {
            // given
            var invalidValhallaOptimizedRouteRequestException =
                new InvalidValhallaOptimizedRouteRequestException(
                    message: "Valhalla optimized route request is invalid, fix the errors and try again.");

            invalidValhallaOptimizedRouteRequestException.AddData(
                key: invalidParameter,
                values: expectedMessage);

            var expectedValhallaOptimizedRouteValidationException =
                new ValhallaOptimizedRouteValidationException(
                    message: "Valhalla optimized route validation error occurred, fix the errors and try again.",
                    innerException: invalidValhallaOptimizedRouteRequestException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.valhallaOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    invalidOptimizedRouteRequest,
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
