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
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Services.Orchestrations.NavigationSessions.Exceptions;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Orchestrations.NavigationSessions
{
    public partial class NavigationOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveRouteIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            NavigationRequest someNavigationRequest = CreateRandomNavigationRequest();

            var expectedNavigationOrchestrationDependencyValidationException =
                new NavigationOrchestrationDependencyValidationException(
                    message: "Navigation orchestration dependency validation error occurred, fix the " +
                        "errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.locationProcessingServiceMock.Setup(service =>
                service.RetrieveLocationAsync(It.IsAny<LocationRequest>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<Route> retrieveNavigationRouteTask =
                this.navigationOrchestrationService.RetrieveNavigationRouteAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationOrchestrationDependencyValidationException
                actualNavigationOrchestrationDependencyValidationException =
                await Assert.ThrowsAsync<NavigationOrchestrationDependencyValidationException>(
                    retrieveNavigationRouteTask.AsTask);

            // then
            actualNavigationOrchestrationDependencyValidationException.Should().BeEquivalentTo(
                expectedNavigationOrchestrationDependencyValidationException);

            this.locationProcessingServiceMock.Verify(service =>
                service.RetrieveLocationAsync(It.IsAny<LocationRequest>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationOrchestrationDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveRouteIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            NavigationRequest someNavigationRequest = CreateRandomNavigationRequest();

            var expectedNavigationOrchestrationDependencyException =
                new NavigationOrchestrationDependencyException(
                    message: "Navigation orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.locationProcessingServiceMock.Setup(service =>
                service.RetrieveLocationAsync(It.IsAny<LocationRequest>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<Route> retrieveNavigationRouteTask =
                this.navigationOrchestrationService.RetrieveNavigationRouteAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationOrchestrationDependencyException actualNavigationOrchestrationDependencyException =
                await Assert.ThrowsAsync<NavigationOrchestrationDependencyException>(
                    retrieveNavigationRouteTask.AsTask);

            // then
            actualNavigationOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedNavigationOrchestrationDependencyException);

            this.locationProcessingServiceMock.Verify(service =>
                service.RetrieveLocationAsync(It.IsAny<LocationRequest>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveRouteIfTimeoutOccursAndLogItAsync()
        {
            // given
            NavigationRequest someNavigationRequest = CreateRandomNavigationRequest();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutNavigationOrchestrationException =
                new TimeoutNavigationOrchestrationException(
                    message: "Failed navigation orchestration timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedNavigationOrchestrationDependencyException =
                new NavigationOrchestrationDependencyException(
                    message: "Navigation orchestration dependency error occurred, contact support.",
                    innerException: timeoutNavigationOrchestrationException);

            this.locationProcessingServiceMock.Setup(service =>
                service.RetrieveLocationAsync(It.IsAny<LocationRequest>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Route> retrieveNavigationRouteTask =
                this.navigationOrchestrationService.RetrieveNavigationRouteAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationOrchestrationDependencyException actualNavigationOrchestrationDependencyException =
                await Assert.ThrowsAsync<NavigationOrchestrationDependencyException>(
                    retrieveNavigationRouteTask.AsTask);

            // then
            actualNavigationOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedNavigationOrchestrationDependencyException);

            this.locationProcessingServiceMock.Verify(service =>
                service.RetrieveLocationAsync(It.IsAny<LocationRequest>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveRouteAsync()
        {
            // given
            NavigationRequest someNavigationRequest = CreateRandomNavigationRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<Route> retrieveNavigationRouteTask =
                this.navigationOrchestrationService.RetrieveNavigationRouteAsync(
                    someNavigationRequest,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveNavigationRouteTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveRouteIfServiceErrorOccursAndLogItAsync()
        {
            // given
            NavigationRequest someNavigationRequest = CreateRandomNavigationRequest();
            var serviceException = new Exception(GetRandomString());

            var failedNavigationOrchestrationServiceException =
                new FailedNavigationOrchestrationServiceException(
                    message: "Failed navigation orchestration service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedNavigationOrchestrationServiceException =
                new NavigationOrchestrationServiceException(
                    message: "Navigation orchestration service error occurred, contact support.",
                    innerException: failedNavigationOrchestrationServiceException);

            this.locationProcessingServiceMock.Setup(service =>
                service.RetrieveLocationAsync(It.IsAny<LocationRequest>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Route> retrieveNavigationRouteTask =
                this.navigationOrchestrationService.RetrieveNavigationRouteAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationOrchestrationServiceException actualNavigationOrchestrationServiceException =
                await Assert.ThrowsAsync<NavigationOrchestrationServiceException>(
                    retrieveNavigationRouteTask.AsTask);

            // then
            actualNavigationOrchestrationServiceException.Should().BeEquivalentTo(
                expectedNavigationOrchestrationServiceException);

            this.locationProcessingServiceMock.Verify(service =>
                service.RetrieveLocationAsync(It.IsAny<LocationRequest>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationOrchestrationServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
