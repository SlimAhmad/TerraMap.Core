// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Services.Foundations.MatchedRoutes.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.MatchedRoutes
{
    public partial class MatchedRouteServiceTests
    {
        public static TheoryData<MatchedRouteRequest, string, string> InvalidMatchedRouteRequests()
        {
            const string pointMessage =
                "At least 2 points are required, with latitude between -90 and 90, " +
                    "longitude between -180 and 180 and an accuracy above 0";

            var time = new DateTimeOffset(2026, 12, 22, 8, 0, 0, TimeSpan.Zero);
            TracePoint point = CreateTracePoint(latitude: 6.5, longitude: 3.4);
            TracePoint inaccuratePoint = CreateTracePoint(latitude: 6.5, longitude: 3.4);
            inaccuratePoint.AccuracyInMeters = 0;
            TracePoint firstPoint = CreateTracePoint(latitude: 6.5, longitude: 3.4);
            firstPoint.RecordedAt = time;
            TracePoint secondPoint = CreateTracePoint(latitude: 6.5, longitude: 3.4);
            secondPoint.RecordedAt = time;
            var invalidMatchedRouteRequests = new TheoryData<MatchedRouteRequest, string, string>();

            foreach (List<TracePoint> points in new List<TracePoint>[]
            {
                null,
                [],
                [point],
                [point, null],
                [point, new TracePoint()],
                [point, inaccuratePoint],
                [point, CreateTracePoint(latitude: 90.1, longitude: 0)],
                [point, CreateTracePoint(latitude: 0, longitude: double.NaN)]
            })
            {
                invalidMatchedRouteRequests.Add(
                    new MatchedRouteRequest { Points = points },
                    nameof(MatchedRouteRequest.Points),
                    pointMessage);
            }

            invalidMatchedRouteRequests.Add(
                new MatchedRouteRequest { Points = [firstPoint, point, secondPoint] },
                nameof(MatchedRouteRequest.Points),
                "Points must be in the order of their times");

            invalidMatchedRouteRequests.Add(
                new MatchedRouteRequest { Points = [point, point], Profile = (RouteProfile)99 },
                nameof(MatchedRouteRequest.Profile),
                "Value is not recognized");

            return invalidMatchedRouteRequests;
        }

        private static TracePoint CreateTracePoint(double latitude, double longitude)
        {
            var tracePoint = new TracePoint();
            tracePoint.Coordinate = new Coordinate { Latitude = latitude, Longitude = longitude };

            return tracePoint;
        }

        public static TheoryData<MatchedRouteRequest, MatchedRouteCapabilities, string>
            UnsupportedMatchedRouteRequests()
        {
            MatchedRouteRequest matchedRouteRequest = CreateRandomMatchedRouteRequest();
            MatchedRouteRequest truckMatchedRouteRequest = CreateRandomMatchedRouteRequest();
            truckMatchedRouteRequest.Profile = RouteProfile.Trucking;
            MatchedRouteCapabilities smallCapabilities = CreateMatchedRouteCapabilities();
            smallCapabilities.MaximumPointCount = 1;

            return new TheoryData<MatchedRouteRequest, MatchedRouteCapabilities, string>
            {
                {
                    matchedRouteRequest,
                    null,
                    "Matched routes are not supported, no matched route provider is registered."
                },
                {
                    truckMatchedRouteRequest,
                    CreateMatchedRouteCapabilities(),
                    "Route profile Trucking is not supported by the provider."
                },
                {
                    matchedRouteRequest,
                    smallCapabilities,
                    "2 points are not supported, the provider supports up to 1."
                }
            };
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfMatchedRouteRequestIsNullAndLogItAsync()
        {
            // given
            MatchedRouteRequest nullMatchedRouteRequest = null;

            var nullMatchedRouteRequestException =
                new NullMatchedRouteRequestException(
                    message: "Matched route request is null.");

            var expectedMatchedRouteValidationException =
                new MatchedRouteValidationException(
                    message: "Matched route validation error occurred, fix the errors and try again.",
                    innerException: nullMatchedRouteRequestException);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.matchedRouteService.RetrieveMatchedRoutesAsync(
                    nullMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            MatchedRouteValidationException actualMatchedRouteValidationException =
                await Assert.ThrowsAsync<MatchedRouteValidationException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualMatchedRouteValidationException.Should().BeEquivalentTo(
                expectedMatchedRouteValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMatchedRouteValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(InvalidMatchedRouteRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfMatchedRouteRequestIsInvalidAndLogItAsync(
            MatchedRouteRequest invalidMatchedRouteRequest,
            string invalidParameter,
            string expectedMessage)
        {
            // given
            var invalidMatchedRouteRequestException =
                new InvalidMatchedRouteRequestException(
                    message: "Matched route request is invalid, fix the errors and try again.");

            invalidMatchedRouteRequestException.AddData(
                key: invalidParameter,
                values: expectedMessage);

            var expectedMatchedRouteValidationException =
                new MatchedRouteValidationException(
                    message: "Matched route validation error occurred, fix the errors and try again.",
                    innerException: invalidMatchedRouteRequestException);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.matchedRouteService.RetrieveMatchedRoutesAsync(
                    invalidMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            MatchedRouteValidationException actualMatchedRouteValidationException =
                await Assert.ThrowsAsync<MatchedRouteValidationException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualMatchedRouteValidationException.Should().BeEquivalentTo(
                expectedMatchedRouteValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMatchedRouteValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(UnsupportedMatchedRouteRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfMatchedRouteRequestIsNotSupportedAndLogItAsync(
            MatchedRouteRequest unsupportedMatchedRouteRequest,
            MatchedRouteCapabilities matchedRouteCapabilities,
            string expectedMessage)
        {
            // given
            var notSupportedMatchedRouteException =
                new NotSupportedMatchedRouteException(
                    message: expectedMessage);

            var expectedMatchedRouteValidationException =
                new MatchedRouteValidationException(
                    message: "Matched route validation error occurred, fix the errors and try again.",
                    innerException: notSupportedMatchedRouteException);

            SetupCapabilities(matchedRouteCapabilities);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.matchedRouteService.RetrieveMatchedRoutesAsync(
                    unsupportedMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            MatchedRouteValidationException actualMatchedRouteValidationException =
                await Assert.ThrowsAsync<MatchedRouteValidationException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualMatchedRouteValidationException.Should().BeEquivalentTo(
                expectedMatchedRouteValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMatchedRouteValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfMatchedRoutesAreNotFoundAndLogItAsync()
        {
            // given
            MatchedRouteRequest someMatchedRouteRequest = CreateRandomMatchedRouteRequest();

            var notFoundMatchedRouteException =
                new NotFoundMatchedRouteException(
                    message: "Could not match the trace to roads.");

            var expectedMatchedRouteValidationException =
                new MatchedRouteValidationException(
                    message: "Matched route validation error occurred, fix the errors and try again.",
                    innerException: notFoundMatchedRouteException);

            SetupCapabilities(CreateMatchedRouteCapabilities());

            this.matchedRouteBrokerMock.Setup(broker =>
                broker.GetMatchedRoutesAsync(someMatchedRouteRequest, It.IsAny<CancellationToken>()))
                    .ReturnsAsync([]);

            // when
            ValueTask<List<MatchedRoute>> retrieveMatchedRoutesTask =
                this.matchedRouteService.RetrieveMatchedRoutesAsync(
                    someMatchedRouteRequest,
                    TestContext.Current.CancellationToken);

            MatchedRouteValidationException actualMatchedRouteValidationException =
                await Assert.ThrowsAsync<MatchedRouteValidationException>(
                    retrieveMatchedRoutesTask.AsTask);

            // then
            actualMatchedRouteValidationException.Should().BeEquivalentTo(
                expectedMatchedRouteValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMatchedRouteValidationException))),
                        Times.Once);

            this.matchedRouteBrokerMock.Verify(broker =>
                broker.GetMatchedRoutesAsync(someMatchedRouteRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
