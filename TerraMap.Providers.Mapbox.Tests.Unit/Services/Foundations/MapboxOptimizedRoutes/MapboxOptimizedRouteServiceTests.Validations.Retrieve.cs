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
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxOptimizedRoutes.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxOptimizedRoutes
{
    public partial class MapboxOptimizedRouteServiceTests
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

            var nullMapboxOptimizedRouteRequestException =
                new NullMapboxOptimizedRouteRequestException(
                    message: "Mapbox optimized route request is null.");

            var expectedMapboxOptimizedRouteValidationException =
                new MapboxOptimizedRouteValidationException(
                    message: "Mapbox optimized route validation error occurred, fix the errors and try again.",
                    innerException: nullMapboxOptimizedRouteRequestException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.mapboxOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    nullOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            MapboxOptimizedRouteValidationException actualMapboxOptimizedRouteValidationException =
                await Assert.ThrowsAsync<MapboxOptimizedRouteValidationException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualMapboxOptimizedRouteValidationException.Should().BeEquivalentTo(
                expectedMapboxOptimizedRouteValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxOptimizedRouteValidationException))),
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
            var invalidMapboxOptimizedRouteRequestException =
                new InvalidMapboxOptimizedRouteRequestException(
                    message: "Mapbox optimized route request is invalid, fix the errors and try again.");

            invalidMapboxOptimizedRouteRequestException.AddData(
                key: invalidParameter,
                values: expectedMessage);

            var expectedMapboxOptimizedRouteValidationException =
                new MapboxOptimizedRouteValidationException(
                    message: "Mapbox optimized route validation error occurred, fix the errors and try again.",
                    innerException: invalidMapboxOptimizedRouteRequestException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.mapboxOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    invalidOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            MapboxOptimizedRouteValidationException actualMapboxOptimizedRouteValidationException =
                await Assert.ThrowsAsync<MapboxOptimizedRouteValidationException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualMapboxOptimizedRouteValidationException.Should().BeEquivalentTo(
                expectedMapboxOptimizedRouteValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxOptimizedRouteValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
