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
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxRouteMatrices.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxRouteMatrices
{
    public partial class MapboxRouteMatrixServiceTests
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

            var nullMapboxRouteMatrixRequestException =
                new NullMapboxRouteMatrixRequestException(
                    message: "Mapbox route matrix request is null.");

            var expectedMapboxRouteMatrixValidationException =
                new MapboxRouteMatrixValidationException(
                    message: "Mapbox route matrix validation error occurred, fix the errors and try again.",
                    innerException: nullMapboxRouteMatrixRequestException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.mapboxRouteMatrixService.RetrieveRouteMatrixAsync(
                    nullRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            MapboxRouteMatrixValidationException actualMapboxRouteMatrixValidationException =
                await Assert.ThrowsAsync<MapboxRouteMatrixValidationException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualMapboxRouteMatrixValidationException.Should().BeEquivalentTo(
                expectedMapboxRouteMatrixValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxRouteMatrixValidationException))),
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
            var invalidMapboxRouteMatrixRequestException =
                new InvalidMapboxRouteMatrixRequestException(
                    message: "Mapbox route matrix request is invalid, fix the errors and try again.");

            invalidMapboxRouteMatrixRequestException.AddData(
                key: invalidParameter,
                values: expectedMessage);

            var expectedMapboxRouteMatrixValidationException =
                new MapboxRouteMatrixValidationException(
                    message: "Mapbox route matrix validation error occurred, fix the errors and try again.",
                    innerException: invalidMapboxRouteMatrixRequestException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.mapboxRouteMatrixService.RetrieveRouteMatrixAsync(
                    invalidRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            MapboxRouteMatrixValidationException actualMapboxRouteMatrixValidationException =
                await Assert.ThrowsAsync<MapboxRouteMatrixValidationException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualMapboxRouteMatrixValidationException.Should().BeEquivalentTo(
                expectedMapboxRouteMatrixValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxRouteMatrixValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
