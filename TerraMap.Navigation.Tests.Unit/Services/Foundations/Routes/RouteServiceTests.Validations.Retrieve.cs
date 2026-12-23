// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Models.Services.Foundations.Routes.Exceptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Foundations.Routes
{
    public partial class RouteServiceTests
    {
        public static TheoryData<RouteRequest, string, string> InvalidRouteRequests()
        {
            const string countMessage = "At least 2 coordinates are required";

            const string worldMessage =
                "Latitude must be between -90 and 90, and longitude between -180 and 180";

            var start = new Coordinate { Latitude = 6.5, Longitude = 3.4 };
            var invalidRouteRequests = new TheoryData<RouteRequest, string, string>();

            foreach (List<Coordinate> waypoints in new List<Coordinate>[] { null, [], [start], [start, null] })
            {
                invalidRouteRequests.Add(
                    new RouteRequest { Waypoints = waypoints },
                    nameof(RouteRequest.Waypoints),
                    countMessage);
            }

            foreach ((double latitude, double longitude) in new[]
            {
                (-90.1, 0.0), (90.1, 0.0), (double.NaN, 0.0), (0.0, -180.1), (0.0, 180.1), (0.0, double.NaN)
            })
            {
                var end = new Coordinate { Latitude = latitude, Longitude = longitude };

                invalidRouteRequests.Add(
                    new RouteRequest { Waypoints = [start, end] },
                    nameof(RouteRequest.Waypoints),
                    worldMessage);
            }

            invalidRouteRequests.Add(
                new RouteRequest { Waypoints = [start, start], Profile = (RouteProfile)99 },
                nameof(RouteRequest.Profile),
                "Value is not recognized");

            foreach ((RouteVehicle routeVehicle, string measure) in CreateInvalidRouteVehicles())
            {
                invalidRouteRequests.Add(
                    new RouteRequest { Waypoints = [start, start], Vehicle = routeVehicle },
                    $"{nameof(RouteRequest.Vehicle)}.{measure}",
                    "Value must be more than 0");
            }

            return invalidRouteRequests;
        }

        private static List<(RouteVehicle RouteVehicle, string Measure)> CreateInvalidRouteVehicles()
        {
            return
            [
                (new RouteVehicle { HeightInMeters = 0 }, nameof(RouteVehicle.HeightInMeters)),
                (new RouteVehicle { WidthInMeters = -1 }, nameof(RouteVehicle.WidthInMeters)),
                (new RouteVehicle { LengthInMeters = double.NaN }, nameof(RouteVehicle.LengthInMeters)),
                (new RouteVehicle { WeightInTonnes = double.PositiveInfinity }, nameof(RouteVehicle.WeightInTonnes)),
                (new RouteVehicle { AxleLoadInTonnes = -0.5 }, nameof(RouteVehicle.AxleLoadInTonnes))
            ];
        }

        public static TheoryData<RouteRequest, RouteCapabilities, string> UnsupportedRouteRequests()
        {
            RouteRequest routeRequest = CreateRandomRouteRequest();
            RouteRequest truckRouteRequest = CreateRandomRouteRequest();
            truckRouteRequest.Profile = RouteProfile.Trucking;
            RouteRequest alternativeRouteRequest = CreateRandomRouteRequest();
            alternativeRouteRequest.IsAlternativesIncluded = true;
            RouteCapabilities fewWaypointCapabilities = CreateRouteCapabilities();
            fewWaypointCapabilities.MaximumWaypointCount = routeRequest.Waypoints.Count - 1;

            var unsupportedRouteRequests = new TheoryData<RouteRequest, RouteCapabilities, string>
            {
                {
                    routeRequest,
                    null,
                    "Routes are not supported, no route provider is registered."
                },
                {
                    truckRouteRequest,
                    CreateRouteCapabilities(),
                    "Route profile Trucking is not supported by the provider."
                },
                {
                    routeRequest,
                    fewWaypointCapabilities,
                    $"{routeRequest.Waypoints.Count} waypoints are not supported, " +
                        $"the provider supports up to {routeRequest.Waypoints.Count - 1}."
                },
                {
                    alternativeRouteRequest,
                    CreateRouteCapabilities(),
                    "Alternative routes are not supported by the provider."
                }            };

            foreach ((RouteVehicle routeVehicle, RouteVehicleLimit limit) in CreateLimitedRouteVehicles())
            {
                RouteRequest vehicleRouteRequest = CreateRandomRouteRequest();
                vehicleRouteRequest.Vehicle = routeVehicle;
                RouteCapabilities otherLimitCapabilities = CreateRouteCapabilities();

                otherLimitCapabilities.VehicleLimits = new Dictionary<RouteProfile, List<RouteVehicleLimit>>
                {
                    [RouteProfile.Driving] = [.. Enum.GetValues<RouteVehicleLimit>().Except([limit])],
                    [RouteProfile.Trucking] = [limit]
                };

                string message =
                    $"Vehicle limit {limit} is not supported by the provider for route profile Driving.";

                unsupportedRouteRequests.Add(vehicleRouteRequest, CreateRouteCapabilities(), message);
                unsupportedRouteRequests.Add(vehicleRouteRequest, otherLimitCapabilities, message);
            }

            return unsupportedRouteRequests;
        }

        private static List<(RouteVehicle RouteVehicle, RouteVehicleLimit Limit)> CreateLimitedRouteVehicles()
        {
            return
            [
                (new RouteVehicle { HeightInMeters = 3.8 }, RouteVehicleLimit.Height),
                (new RouteVehicle { WidthInMeters = 2.5 }, RouteVehicleLimit.Width),
                (new RouteVehicle { LengthInMeters = 16.5 }, RouteVehicleLimit.Length),
                (new RouteVehicle { WeightInTonnes = 30 }, RouteVehicleLimit.Weight),
                (new RouteVehicle { AxleLoadInTonnes = 10 }, RouteVehicleLimit.AxleLoad),
                (new RouteVehicle { IsCarryingHazardousGoods = true }, RouteVehicleLimit.HazardousGoods)
            ];
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRouteRequestIsNullAndLogItAsync()
        {
            // given
            RouteRequest nullRouteRequest = null;

            var nullRouteRequestException =
                new NullRouteRequestException(
                    message: "Route request is null.");

            var expectedRouteValidationException =
                new RouteValidationException(
                    message: "Route validation error occurred, fix the errors and try again.",
                    innerException: nullRouteRequestException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.routeService.RetrieveRoutesAsync(
                    nullRouteRequest,
                    TestContext.Current.CancellationToken);

            RouteValidationException actualRouteValidationException =
                await Assert.ThrowsAsync<RouteValidationException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualRouteValidationException.Should().BeEquivalentTo(
                expectedRouteValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(InvalidRouteRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRouteRequestIsInvalidAndLogItAsync(
            RouteRequest invalidRouteRequest,
            string invalidParameter,
            string expectedMessage)
        {
            // given
            var invalidRouteRequestException =
                new InvalidRouteRequestException(
                    message: "Route request is invalid, fix the errors and try again.");

            invalidRouteRequestException.AddData(
                key: invalidParameter,
                values: expectedMessage);

            var expectedRouteValidationException =
                new RouteValidationException(
                    message: "Route validation error occurred, fix the errors and try again.",
                    innerException: invalidRouteRequestException);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.routeService.RetrieveRoutesAsync(
                    invalidRouteRequest,
                    TestContext.Current.CancellationToken);

            RouteValidationException actualRouteValidationException =
                await Assert.ThrowsAsync<RouteValidationException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualRouteValidationException.Should().BeEquivalentTo(
                expectedRouteValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(UnsupportedRouteRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRouteRequestIsNotSupportedAndLogItAsync(
            RouteRequest unsupportedRouteRequest,
            RouteCapabilities routeCapabilities,
            string expectedMessage)
        {
            // given
            var notSupportedRouteException =
                new NotSupportedRouteException(
                    message: expectedMessage);

            var expectedRouteValidationException =
                new RouteValidationException(
                    message: "Route validation error occurred, fix the errors and try again.",
                    innerException: notSupportedRouteException);

            SetupCapabilities(routeCapabilities);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.routeService.RetrieveRoutesAsync(
                    unsupportedRouteRequest,
                    TestContext.Current.CancellationToken);

            RouteValidationException actualRouteValidationException =
                await Assert.ThrowsAsync<RouteValidationException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualRouteValidationException.Should().BeEquivalentTo(
                expectedRouteValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRoutesAreNotFoundAndLogItAsync()
        {
            // given
            RouteRequest someRouteRequest = CreateRandomRouteRequest();

            var notFoundRouteException =
                new NotFoundRouteException(
                    message: "Could not find a route through the waypoints.");

            var expectedRouteValidationException =
                new RouteValidationException(
                    message: "Route validation error occurred, fix the errors and try again.",
                    innerException: notFoundRouteException);

            SetupCapabilities(CreateRouteCapabilities());

            this.routeBrokerMock.Setup(broker =>
                broker.GetRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()))
                    .ReturnsAsync([]);

            // when
            ValueTask<List<Route>> retrieveRoutesTask =
                this.routeService.RetrieveRoutesAsync(
                    someRouteRequest,
                    TestContext.Current.CancellationToken);

            RouteValidationException actualRouteValidationException =
                await Assert.ThrowsAsync<RouteValidationException>(
                    retrieveRoutesTask.AsTask);

            // then
            actualRouteValidationException.Should().BeEquivalentTo(
                expectedRouteValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteValidationException))),
                        Times.Once);

            this.routeBrokerMock.Verify(broker =>
                broker.GetRoutesAsync(someRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
