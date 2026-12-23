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
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Core.Models.Services.Foundations.NavigationSessions.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.NavigationSessions
{
    public partial class NavigationSessionServiceTests
    {
        public static TheoryData<List<Coordinate>> InvalidWaypoints()
        {
            return new TheoryData<List<Coordinate>>
            {
                (List<Coordinate>)null,
                new List<Coordinate>(),
                new List<Coordinate> { null },
                new List<Coordinate> { new Coordinate { Latitude = 90.1 } },
                new List<Coordinate> { new Coordinate { Longitude = double.NaN } }
            };
        }

        [Theory]
        [MemberData(nameof(InvalidWaypoints))]
        public async Task ShouldThrowValidationExceptionOnStartIfWaypointsAreInvalidAndLogItAsync(
            List<Coordinate> invalidWaypoints)
        {
            // given
            NavigationRequest invalidNavigationRequest = CreateRandomNavigationRequest();
            invalidNavigationRequest.Waypoints = invalidWaypoints;

            var invalidNavigationSessionException =
                new InvalidNavigationSessionException(
                    message: "Navigation session is invalid, fix the errors and try again.");

            invalidNavigationSessionException.AddData(
                key: "Waypoints",
                values: "At least one coordinate with latitude between -90 and 90 " +
                    "and longitude between -180 and 180 is required");

            var expectedNavigationSessionValidationException =
                new NavigationSessionValidationException(
                    message: "Navigation session validation error occurred, fix the errors and try again.",
                    innerException: invalidNavigationSessionException);

            // when
            ValueTask<NavigationSession> startNavigationSessionTask =
                this.navigationSessionService.StartNavigationSessionAsync(
                    invalidNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationSessionValidationException actualNavigationSessionValidationException =
                await Assert.ThrowsAsync<NavigationSessionValidationException>(
                    startNavigationSessionTask.AsTask);

            // then
            actualNavigationSessionValidationException.Should().BeEquivalentTo(
                expectedNavigationSessionValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationSessionValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnStartIfNavigationRequestIsNullAndLogItAsync()
        {
            // given
            NavigationRequest nullNavigationRequest = null;

            var nullNavigationSessionException =
                new NullNavigationSessionException(
                    message: "Navigation request is null.");

            var expectedNavigationSessionValidationException =
                new NavigationSessionValidationException(
                    message: "Navigation session validation error occurred, fix the errors and try again.",
                    innerException: nullNavigationSessionException);

            // when
            ValueTask<NavigationSession> startNavigationSessionTask =
                this.navigationSessionService.StartNavigationSessionAsync(
                    nullNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationSessionValidationException actualNavigationSessionValidationException =
                await Assert.ThrowsAsync<NavigationSessionValidationException>(
                    startNavigationSessionTask.AsTask);

            // then
            actualNavigationSessionValidationException.Should().BeEquivalentTo(
                expectedNavigationSessionValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationSessionValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnStartIfNavigationIsNotSupportedAndLogItAsync()
        {
            // given
            NavigationRequest someValue = CreateRandomNavigationRequest();
            var notSupportedException = new NotSupportedException(GetRandomString());

            var notSupportedNavigationSessionException =
                new NotSupportedNavigationSessionException(
                    message: "Navigation is not supported, no navigation provider is registered.",
                    innerException: notSupportedException,
                    data: notSupportedException.Data);

            var expectedNavigationSessionValidationException =
                new NavigationSessionValidationException(
                    message: "Navigation session validation error occurred, fix the errors and try again.",
                    innerException: notSupportedNavigationSessionException);

            this.navigationBrokerMock.Setup(broker =>
                broker.StartNavigationSessionAsync(
                    It.IsAny<NavigationRequest>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(notSupportedException);

            // when
            ValueTask<NavigationSession> startNavigationSessionTask =
                this.navigationSessionService.StartNavigationSessionAsync(
                    someValue,
                    TestContext.Current.CancellationToken);

            NavigationSessionValidationException actualNavigationSessionValidationException =
                await Assert.ThrowsAsync<NavigationSessionValidationException>(
                    startNavigationSessionTask.AsTask);

            // then
            actualNavigationSessionValidationException.Should().BeEquivalentTo(
                expectedNavigationSessionValidationException);

            this.navigationBrokerMock.Verify(broker =>
                broker.StartNavigationSessionAsync(
                    It.IsAny<NavigationRequest>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationSessionValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
