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
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Services.Foundations.OptimizedRoutes.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.OptimizedRoutes
{
    public partial class OptimizedRouteServiceTests
    {
        public static TheoryData<OptimizedRouteRequest, string, string> InvalidOptimizedRouteRequests()
        {
            const string stopMessage =
                "At least 2 stops are required, with latitude between -90 and 90 " +
                    "and longitude between -180 and 180";

            var somewhere = new Coordinate { Latitude = 6.5, Longitude = 3.4 };
            var invalidOptimizedRouteRequests = new TheoryData<OptimizedRouteRequest, string, string>();

            foreach (List<Coordinate> stops in new List<Coordinate>[]
            {
                null,
                [],
                [somewhere],
                [somewhere, null],
                [somewhere, new Coordinate { Latitude = -90.1 }],
                [somewhere, new Coordinate { Latitude = 90.1 }],
                [somewhere, new Coordinate { Latitude = double.NaN }],
                [somewhere, new Coordinate { Longitude = -180.1 }],
                [somewhere, new Coordinate { Longitude = 180.1 }],
                [somewhere, new Coordinate { Longitude = double.NaN }]
            })
            {
                invalidOptimizedRouteRequests.Add(
                    new OptimizedRouteRequest { Stops = stops },
                    nameof(OptimizedRouteRequest.Stops),
                    stopMessage);
            }

            var unknownProfileRequest = new OptimizedRouteRequest
            {
                Stops = [somewhere, somewhere],
                Profile = (RouteProfile)99
            };

            invalidOptimizedRouteRequests.Add(
                unknownProfileRequest,
                nameof(OptimizedRouteRequest.Profile),
                "Value is not recognized");

            return invalidOptimizedRouteRequests;
        }

        public static TheoryData<OptimizedRouteRequest, OptimizedRouteCapabilities, string>
            UnsupportedOptimizedRouteRequests()
        {
            OptimizedRouteRequest optimizedRouteRequest = CreateRandomOptimizedRouteRequest();
            OptimizedRouteRequest truckOptimizedRouteRequest = CreateRandomOptimizedRouteRequest();
            truckOptimizedRouteRequest.Profile = RouteProfile.Trucking;
            OptimizedRouteCapabilities smallCapabilities = CreateOptimizedRouteCapabilities();
            smallCapabilities.MaximumStopCount = 3;

            return new TheoryData<OptimizedRouteRequest, OptimizedRouteCapabilities, string>
            {
                {
                    optimizedRouteRequest,
                    null,
                    "Optimized routes are not supported, no optimized route provider is registered."
                },
                {
                    truckOptimizedRouteRequest,
                    CreateOptimizedRouteCapabilities(),
                    "Route profile Trucking is not supported by the provider."
                },
                {
                    optimizedRouteRequest,
                    smallCapabilities,
                    "4 stops are not supported, the provider supports up to 3."
                }
            };
        }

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

        [Theory]
        [MemberData(nameof(InvalidOptimizedRouteRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfOptimizedRouteRequestIsInvalidAndLogItAsync(
            OptimizedRouteRequest invalidOptimizedRouteRequest,
            string invalidParameter,
            string expectedMessage)
        {
            // given
            var invalidOptimizedRouteRequestException =
                new InvalidOptimizedRouteRequestException(
                    message: "Optimized route request is invalid, fix the errors and try again.");

            invalidOptimizedRouteRequestException.AddData(
                key: invalidParameter,
                values: expectedMessage);

            var expectedOptimizedRouteValidationException =
                new OptimizedRouteValidationException(
                    message: "Optimized route validation error occurred, fix the errors and try again.",
                    innerException: invalidOptimizedRouteRequestException);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.optimizedRouteService.RetrieveOptimizedRouteAsync(
                    invalidOptimizedRouteRequest,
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

        [Theory]
        [MemberData(nameof(UnsupportedOptimizedRouteRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfOptimizedRouteRequestIsNotSupportedAndLogItAsync(
            OptimizedRouteRequest unsupportedOptimizedRouteRequest,
            OptimizedRouteCapabilities optimizedRouteCapabilities,
            string expectedMessage)
        {
            // given
            var notSupportedOptimizedRouteException =
                new NotSupportedOptimizedRouteException(
                    message: expectedMessage);

            var expectedOptimizedRouteValidationException =
                new OptimizedRouteValidationException(
                    message: "Optimized route validation error occurred, fix the errors and try again.",
                    innerException: notSupportedOptimizedRouteException);

            SetupCapabilities(optimizedRouteCapabilities);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.optimizedRouteService.RetrieveOptimizedRouteAsync(
                    unsupportedOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            OptimizedRouteValidationException actualOptimizedRouteValidationException =
                await Assert.ThrowsAsync<OptimizedRouteValidationException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualOptimizedRouteValidationException.Should().BeEquivalentTo(
                expectedOptimizedRouteValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOptimizedRouteValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfOptimizedRouteIsNotFoundAndLogItAsync()
        {
            // given
            OptimizedRouteRequest someOptimizedRouteRequest = CreateRandomOptimizedRouteRequest();
            OptimizedRoute noOptimizedRoute = null;

            var notFoundOptimizedRouteException =
                new NotFoundOptimizedRouteException(
                    message: "Could not find a route through the stops.");

            var expectedOptimizedRouteValidationException =
                new OptimizedRouteValidationException(
                    message: "Optimized route validation error occurred, fix the errors and try again.",
                    innerException: notFoundOptimizedRouteException);

            SetupCapabilities(CreateOptimizedRouteCapabilities());

            this.optimizedRouteBrokerMock.Setup(broker =>
                broker.GetOptimizedRouteAsync(someOptimizedRouteRequest, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(noOptimizedRoute);

            // when
            ValueTask<OptimizedRoute> retrieveOptimizedRouteTask =
                this.optimizedRouteService.RetrieveOptimizedRouteAsync(
                    someOptimizedRouteRequest,
                    TestContext.Current.CancellationToken);

            OptimizedRouteValidationException actualOptimizedRouteValidationException =
                await Assert.ThrowsAsync<OptimizedRouteValidationException>(
                    retrieveOptimizedRouteTask.AsTask);

            // then
            actualOptimizedRouteValidationException.Should().BeEquivalentTo(
                expectedOptimizedRouteValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOptimizedRouteValidationException))),
                        Times.Once);

            this.optimizedRouteBrokerMock.Verify(broker =>
                broker.GetOptimizedRouteAsync(someOptimizedRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
