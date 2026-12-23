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

            return invalidRouteRequests;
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
    }
}
