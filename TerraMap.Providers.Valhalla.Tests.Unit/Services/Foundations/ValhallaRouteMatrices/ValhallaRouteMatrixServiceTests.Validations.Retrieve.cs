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
using TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaRouteMatrices.Exceptions;

namespace TerraMap.Providers.Valhalla.Tests.Unit.Services.Foundations.ValhallaRouteMatrices
{
    public partial class ValhallaRouteMatrixServiceTests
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

            var nullValhallaRouteMatrixRequestException =
                new NullValhallaRouteMatrixRequestException(
                    message: "Valhalla route matrix request is null.");

            var expectedValhallaRouteMatrixValidationException =
                new ValhallaRouteMatrixValidationException(
                    message: "Valhalla route matrix validation error occurred, fix the errors and try again.",
                    innerException: nullValhallaRouteMatrixRequestException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.valhallaRouteMatrixService.RetrieveRouteMatrixAsync(
                    nullRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            ValhallaRouteMatrixValidationException actualValhallaRouteMatrixValidationException =
                await Assert.ThrowsAsync<ValhallaRouteMatrixValidationException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualValhallaRouteMatrixValidationException.Should().BeEquivalentTo(
                expectedValhallaRouteMatrixValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedValhallaRouteMatrixValidationException))),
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
            var invalidValhallaRouteMatrixRequestException =
                new InvalidValhallaRouteMatrixRequestException(
                    message: "Valhalla route matrix request is invalid, fix the errors and try again.");

            invalidValhallaRouteMatrixRequestException.AddData(
                key: invalidParameter,
                values: expectedMessage);

            var expectedValhallaRouteMatrixValidationException =
                new ValhallaRouteMatrixValidationException(
                    message: "Valhalla route matrix validation error occurred, fix the errors and try again.",
                    innerException: invalidValhallaRouteMatrixRequestException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.valhallaRouteMatrixService.RetrieveRouteMatrixAsync(
                    invalidRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            ValhallaRouteMatrixValidationException actualValhallaRouteMatrixValidationException =
                await Assert.ThrowsAsync<ValhallaRouteMatrixValidationException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualValhallaRouteMatrixValidationException.Should().BeEquivalentTo(
                expectedValhallaRouteMatrixValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedValhallaRouteMatrixValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
