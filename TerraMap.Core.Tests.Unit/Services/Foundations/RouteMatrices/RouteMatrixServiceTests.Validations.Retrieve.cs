// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Services.Foundations.RouteMatrices.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.RouteMatrices
{
    public partial class RouteMatrixServiceTests
    {
        public static TheoryData<RouteMatrixRequest, string, string> InvalidRouteMatrixRequests()
        {
            const string coordinateMessage =
                "At least 1 coordinate is required, with latitude between -90 and 90 " +
                    "and longitude between -180 and 180";

            var somewhere = new Coordinate { Latitude = 6.5, Longitude = 3.4 };
            var invalidRouteMatrixRequests = new TheoryData<RouteMatrixRequest, string, string>();

            foreach (List<Coordinate> coordinates in new List<Coordinate>[]
            {
                null,
                [],
                [somewhere, null],
                [new Coordinate { Latitude = -90.1 }],
                [new Coordinate { Latitude = 90.1 }],
                [new Coordinate { Latitude = double.NaN }],
                [new Coordinate { Longitude = -180.1 }],
                [new Coordinate { Longitude = 180.1 }],
                [new Coordinate { Longitude = double.NaN }]
            })
            {
                invalidRouteMatrixRequests.Add(
                    new RouteMatrixRequest { Origins = coordinates, Destinations = [somewhere] },
                    nameof(RouteMatrixRequest.Origins),
                    coordinateMessage);

                invalidRouteMatrixRequests.Add(
                    new RouteMatrixRequest { Origins = [somewhere], Destinations = coordinates },
                    nameof(RouteMatrixRequest.Destinations),
                    coordinateMessage);
            }

            var unknownProfileRequest = new RouteMatrixRequest
            {
                Origins = [somewhere],
                Destinations = [somewhere],
                Profile = (RouteProfile)99
            };

            invalidRouteMatrixRequests.Add(
                unknownProfileRequest,
                nameof(RouteMatrixRequest.Profile),
                "Value is not recognized");

            return invalidRouteMatrixRequests;
        }

        public static TheoryData<RouteMatrixRequest, RouteMatrixCapabilities, string>
            UnsupportedRouteMatrixRequests()
        {
            RouteMatrixRequest routeMatrixRequest = CreateRandomRouteMatrixRequest();
            RouteMatrixRequest truckRouteMatrixRequest = CreateRandomRouteMatrixRequest();
            truckRouteMatrixRequest.Profile = RouteProfile.Trucking;
            RouteMatrixCapabilities smallCapabilities = CreateRouteMatrixCapabilities();
            smallCapabilities.MaximumCoordinateCount = 3;

            return new TheoryData<RouteMatrixRequest, RouteMatrixCapabilities, string>
            {
                {
                    routeMatrixRequest,
                    null,
                    "Route matrices are not supported, no route matrix provider is registered."
                },
                {
                    truckRouteMatrixRequest,
                    CreateRouteMatrixCapabilities(),
                    "Route profile Trucking is not supported by the provider."
                },
                {
                    routeMatrixRequest,
                    smallCapabilities,
                    "4 coordinates are not supported, the provider supports up to 3."
                }
            };
        }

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

        [Theory]
        [MemberData(nameof(InvalidRouteMatrixRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRouteMatrixRequestIsInvalidAndLogItAsync(
            RouteMatrixRequest invalidRouteMatrixRequest,
            string invalidParameter,
            string expectedMessage)
        {
            // given
            var invalidRouteMatrixRequestException =
                new InvalidRouteMatrixRequestException(
                    message: "Route matrix request is invalid, fix the errors and try again.");

            invalidRouteMatrixRequestException.AddData(
                key: invalidParameter,
                values: expectedMessage);

            var expectedRouteMatrixValidationException =
                new RouteMatrixValidationException(
                    message: "Route matrix validation error occurred, fix the errors and try again.",
                    innerException: invalidRouteMatrixRequestException);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.routeMatrixService.RetrieveRouteMatrixAsync(
                    invalidRouteMatrixRequest,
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

        [Theory]
        [MemberData(nameof(UnsupportedRouteMatrixRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRouteMatrixRequestIsNotSupportedAndLogItAsync(
            RouteMatrixRequest unsupportedRouteMatrixRequest,
            RouteMatrixCapabilities routeMatrixCapabilities,
            string expectedMessage)
        {
            // given
            var notSupportedRouteMatrixException =
                new NotSupportedRouteMatrixException(
                    message: expectedMessage);

            var expectedRouteMatrixValidationException =
                new RouteMatrixValidationException(
                    message: "Route matrix validation error occurred, fix the errors and try again.",
                    innerException: notSupportedRouteMatrixException);

            SetupCapabilities(routeMatrixCapabilities);

            // when
            ValueTask<RouteMatrix> retrieveRouteMatrixTask =
                this.routeMatrixService.RetrieveRouteMatrixAsync(
                    unsupportedRouteMatrixRequest,
                    TestContext.Current.CancellationToken);

            RouteMatrixValidationException actualRouteMatrixValidationException =
                await Assert.ThrowsAsync<RouteMatrixValidationException>(
                    retrieveRouteMatrixTask.AsTask);

            // then
            actualRouteMatrixValidationException.Should().BeEquivalentTo(
                expectedRouteMatrixValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteMatrixValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
