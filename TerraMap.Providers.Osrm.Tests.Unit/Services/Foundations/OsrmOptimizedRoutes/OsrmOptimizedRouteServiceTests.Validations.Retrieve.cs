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
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmOptimizedRoutes.Exceptions;

namespace TerraMap.Providers.Osrm.Tests.Unit.Services.Foundations.OsrmOptimizedRoutes
{
    public partial class OsrmOptimizedRouteServiceTests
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

            var nullOsrmOptimizedRouteRequestException =
                new NullOsrmOptimizedRouteRequestException(
                    message: "OSRM optimized route request is null.");

            var expectedOsrmOptimizedRouteValidationException =
                new OsrmOptimizedRouteValidationException(
                    message: "OSRM optimized route validation error occurred, fix the errors and try again.",
                    innerException: nullOsrmOptimizedRouteRequestException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.osrmOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    nullOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            OsrmOptimizedRouteValidationException actualOsrmOptimizedRouteValidationException =
                await Assert.ThrowsAsync<OsrmOptimizedRouteValidationException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualOsrmOptimizedRouteValidationException.Should().BeEquivalentTo(
                expectedOsrmOptimizedRouteValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOsrmOptimizedRouteValidationException))),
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
            var invalidOsrmOptimizedRouteRequestException =
                new InvalidOsrmOptimizedRouteRequestException(
                    message: "OSRM optimized route request is invalid, fix the errors and try again.");

            invalidOsrmOptimizedRouteRequestException.AddData(
                key: invalidParameter,
                values: expectedMessage);

            var expectedOsrmOptimizedRouteValidationException =
                new OsrmOptimizedRouteValidationException(
                    message: "OSRM optimized route validation error occurred, fix the errors and try again.",
                    innerException: invalidOsrmOptimizedRouteRequestException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.osrmOptimizedRouteService.RetrieveOptimizedRouteAsync(
                    invalidOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            OsrmOptimizedRouteValidationException actualOsrmOptimizedRouteValidationException =
                await Assert.ThrowsAsync<OsrmOptimizedRouteValidationException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualOsrmOptimizedRouteValidationException.Should().BeEquivalentTo(
                expectedOsrmOptimizedRouteValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOsrmOptimizedRouteValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
