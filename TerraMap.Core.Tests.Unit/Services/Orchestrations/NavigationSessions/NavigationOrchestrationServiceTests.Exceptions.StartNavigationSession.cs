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
        public async Task ShouldThrowDependencyValidationExceptionOnStartIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            NavigationRequest someNavigationRequest = CreateRandomNavigationRequest();

            var expectedNavigationOrchestrationDependencyValidationException =
                new NavigationOrchestrationDependencyValidationException(
                    message: "Navigation orchestration dependency validation error occurred, fix the " +
                        "errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.navigationSessionProcessingServiceMock.Setup(service =>
                service.StartNavigationSessionAsync(someNavigationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<NavigationSession> startNavigationSessionTask =
                this.navigationOrchestrationService.StartNavigationSessionAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationOrchestrationDependencyValidationException
                actualNavigationOrchestrationDependencyValidationException =
                await Assert.ThrowsAsync<NavigationOrchestrationDependencyValidationException>(
                    startNavigationSessionTask.AsTask);

            // then
            actualNavigationOrchestrationDependencyValidationException.Should().BeEquivalentTo(
                expectedNavigationOrchestrationDependencyValidationException);

            this.navigationSessionProcessingServiceMock.Verify(service =>
                service.StartNavigationSessionAsync(someNavigationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationOrchestrationDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnStartIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            NavigationRequest someNavigationRequest = CreateRandomNavigationRequest();

            var expectedNavigationOrchestrationDependencyException =
                new NavigationOrchestrationDependencyException(
                    message: "Navigation orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.navigationSessionProcessingServiceMock.Setup(service =>
                service.StartNavigationSessionAsync(someNavigationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<NavigationSession> startNavigationSessionTask =
                this.navigationOrchestrationService.StartNavigationSessionAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationOrchestrationDependencyException actualNavigationOrchestrationDependencyException =
                await Assert.ThrowsAsync<NavigationOrchestrationDependencyException>(
                    startNavigationSessionTask.AsTask);

            // then
            actualNavigationOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedNavigationOrchestrationDependencyException);

            this.navigationSessionProcessingServiceMock.Verify(service =>
                service.StartNavigationSessionAsync(someNavigationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnStartIfTimeoutOccursAndLogItAsync()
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

            this.navigationSessionProcessingServiceMock.Setup(service =>
                service.StartNavigationSessionAsync(someNavigationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<NavigationSession> startNavigationSessionTask =
                this.navigationOrchestrationService.StartNavigationSessionAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationOrchestrationDependencyException actualNavigationOrchestrationDependencyException =
                await Assert.ThrowsAsync<NavigationOrchestrationDependencyException>(
                    startNavigationSessionTask.AsTask);

            // then
            actualNavigationOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedNavigationOrchestrationDependencyException);

            this.navigationSessionProcessingServiceMock.Verify(service =>
                service.StartNavigationSessionAsync(someNavigationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnStartAsync()
        {
            // given
            NavigationRequest someNavigationRequest = CreateRandomNavigationRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<NavigationSession> startNavigationSessionTask =
                this.navigationOrchestrationService.StartNavigationSessionAsync(
                    someNavigationRequest,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                startNavigationSessionTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnStartIfServiceErrorOccursAndLogItAsync()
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

            this.navigationSessionProcessingServiceMock.Setup(service =>
                service.StartNavigationSessionAsync(someNavigationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<NavigationSession> startNavigationSessionTask =
                this.navigationOrchestrationService.StartNavigationSessionAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationOrchestrationServiceException actualNavigationOrchestrationServiceException =
                await Assert.ThrowsAsync<NavigationOrchestrationServiceException>(
                    startNavigationSessionTask.AsTask);

            // then
            actualNavigationOrchestrationServiceException.Should().BeEquivalentTo(
                expectedNavigationOrchestrationServiceException);

            this.navigationSessionProcessingServiceMock.Verify(service =>
                service.StartNavigationSessionAsync(someNavigationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationOrchestrationServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
