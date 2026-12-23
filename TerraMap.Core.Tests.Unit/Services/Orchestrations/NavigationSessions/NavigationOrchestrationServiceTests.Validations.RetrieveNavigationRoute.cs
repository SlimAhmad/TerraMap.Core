// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Services.Orchestrations.NavigationSessions.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Orchestrations.NavigationSessions
{
    public partial class NavigationOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveRouteIfNavigationRequestIsNullAndLogItAsync()
        {
            // given
            NavigationRequest nullNavigationRequest = null;

            var nullNavigationOrchestrationException =
                new NullNavigationOrchestrationException(message: "Navigation request with waypoints is required.");

            var expectedNavigationOrchestrationValidationException =
                new NavigationOrchestrationValidationException(
                    message: "Navigation orchestration validation error occurred, fix the errors and try again.",
                    innerException: nullNavigationOrchestrationException);

            // when
            ValueTask<Route> navigationTask =
                this.navigationOrchestrationService.RetrieveNavigationRouteAsync(
                    nullNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationOrchestrationValidationException actualNavigationOrchestrationValidationException =
                await Assert.ThrowsAsync<NavigationOrchestrationValidationException>(
                    navigationTask.AsTask);

            // then
            actualNavigationOrchestrationValidationException.Should().BeEquivalentTo(
                expectedNavigationOrchestrationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationOrchestrationValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveRouteIfWaypointsAreNullAndLogItAsync()
        {
            // given
            var invalidNavigationRequest = new NavigationRequest();

            var nullNavigationOrchestrationException =
                new NullNavigationOrchestrationException(message: "Navigation request with waypoints is required.");

            var expectedNavigationOrchestrationValidationException =
                new NavigationOrchestrationValidationException(
                    message: "Navigation orchestration validation error occurred, fix the errors and try again.",
                    innerException: nullNavigationOrchestrationException);

            // when
            ValueTask<Route> navigationTask =
                this.navigationOrchestrationService.RetrieveNavigationRouteAsync(
                    invalidNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationOrchestrationValidationException actualNavigationOrchestrationValidationException =
                await Assert.ThrowsAsync<NavigationOrchestrationValidationException>(
                    navigationTask.AsTask);

            // then
            actualNavigationOrchestrationValidationException.Should().BeEquivalentTo(
                expectedNavigationOrchestrationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationOrchestrationValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
