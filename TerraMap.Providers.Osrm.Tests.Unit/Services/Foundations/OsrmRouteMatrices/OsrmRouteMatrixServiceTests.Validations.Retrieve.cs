// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmRouteMatrices.Exceptions;

namespace TerraMap.Providers.Osrm.Tests.Unit.Services.Foundations.OsrmRouteMatrices
{
    public partial class OsrmRouteMatrixServiceTests
    {
        public static TheoryData<RouteMatrixRequest, string, string> InvalidRequests()
        {
            const string message = "Coordinates are required";

            return new TheoryData<RouteMatrixRequest, string, string>
            {
                { new RouteMatrixRequest { Destinations = [] }, nameof(RouteMatrixRequest.Origins), message },
                { new RouteMatrixRequest { Origins = [] }, nameof(RouteMatrixRequest.Destinations), message },
                {
                    new RouteMatrixRequest { Origins = [null], Destinations = [] },
                    nameof(RouteMatrixRequest.Origins),
                    message
                }
            };
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRequestIsNullAndLogItAsync()
        {
            // given
            RouteMatrixRequest nullRouteMatrixRequest = null;

            var nullOsrmRouteMatrixRequestException =
                new NullOsrmRouteMatrixRequestException(
                    message: "OSRM route matrix request is null.");

            var expectedOsrmRouteMatrixValidationException =
                new OsrmRouteMatrixValidationException(
                    message: "OSRM route matrix validation error occurred, fix the errors and try again.",
                    innerException: nullOsrmRouteMatrixRequestException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.osrmRouteMatrixService.RetrieveRouteMatrixAsync(
                    nullRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            OsrmRouteMatrixValidationException actualOsrmRouteMatrixValidationException =
                await Assert.ThrowsAsync<OsrmRouteMatrixValidationException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualOsrmRouteMatrixValidationException.Should().BeEquivalentTo(
                expectedOsrmRouteMatrixValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOsrmRouteMatrixValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(InvalidRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRequestIsInvalidAndLogItAsync(
            RouteMatrixRequest invalidRouteMatrixRequest,
            string invalidParameter,
            string expectedMessage)
        {
            // given
            var invalidOsrmRouteMatrixRequestException =
                new InvalidOsrmRouteMatrixRequestException(
                    message: "OSRM route matrix request is invalid, fix the errors and try again.");

            invalidOsrmRouteMatrixRequestException.AddData(
                key: invalidParameter,
                values: expectedMessage);

            var expectedOsrmRouteMatrixValidationException =
                new OsrmRouteMatrixValidationException(
                    message: "OSRM route matrix validation error occurred, fix the errors and try again.",
                    innerException: invalidOsrmRouteMatrixRequestException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.osrmRouteMatrixService.RetrieveRouteMatrixAsync(
                    invalidRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            OsrmRouteMatrixValidationException actualOsrmRouteMatrixValidationException =
                await Assert.ThrowsAsync<OsrmRouteMatrixValidationException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualOsrmRouteMatrixValidationException.Should().BeEquivalentTo(
                expectedOsrmRouteMatrixValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOsrmRouteMatrixValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
