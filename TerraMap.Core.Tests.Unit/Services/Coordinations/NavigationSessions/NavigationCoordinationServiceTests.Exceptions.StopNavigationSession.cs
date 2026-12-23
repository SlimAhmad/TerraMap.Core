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
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Services.Coordinations.NavigationSessions.Exceptions;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Coordinations.NavigationSessions
{
    public partial class NavigationCoordinationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task ShouldThrowDependencyValidationExceptionOnStopIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            Guid someNavigationSessionId = Guid.NewGuid();

            var expectedNavigationCoordinationDependencyValidationException =
                new NavigationCoordinationDependencyValidationException(
                    message: "Navigation coordination dependency validation error occurred, fix the " +
                        "errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.navigationOrchestrationServiceMock.Setup(service =>
                service.StopNavigationSessionAsync(someNavigationSessionId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<NavigationSession> stopNavigationSessionTask =
                this.navigationCoordinationService.StopNavigationSessionAsync(
                    someNavigationSessionId,
                    TestContext.Current.CancellationToken);

            NavigationCoordinationDependencyValidationException
                actualNavigationCoordinationDependencyValidationException =
                await Assert.ThrowsAsync<NavigationCoordinationDependencyValidationException>(
                    stopNavigationSessionTask.AsTask);

            // then
            actualNavigationCoordinationDependencyValidationException.Should().BeEquivalentTo(
                expectedNavigationCoordinationDependencyValidationException);

            this.navigationOrchestrationServiceMock.Verify(service =>
                service.StopNavigationSessionAsync(someNavigationSessionId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationCoordinationDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnStopIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            Guid someNavigationSessionId = Guid.NewGuid();

            var expectedNavigationCoordinationDependencyException =
                new NavigationCoordinationDependencyException(
                    message: "Navigation coordination dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.navigationOrchestrationServiceMock.Setup(service =>
                service.StopNavigationSessionAsync(someNavigationSessionId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<NavigationSession> stopNavigationSessionTask =
                this.navigationCoordinationService.StopNavigationSessionAsync(
                    someNavigationSessionId,
                    TestContext.Current.CancellationToken);

            NavigationCoordinationDependencyException actualNavigationCoordinationDependencyException =
                await Assert.ThrowsAsync<NavigationCoordinationDependencyException>(
                    stopNavigationSessionTask.AsTask);

            // then
            actualNavigationCoordinationDependencyException.Should().BeEquivalentTo(
                expectedNavigationCoordinationDependencyException);

            this.navigationOrchestrationServiceMock.Verify(service =>
                service.StopNavigationSessionAsync(someNavigationSessionId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationCoordinationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnStopIfTimeoutOccursAndLogItAsync()
        {
            // given
            Guid someNavigationSessionId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutNavigationCoordinationException =
                new TimeoutNavigationCoordinationException(
                    message: "Failed navigation coordination timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedNavigationCoordinationDependencyException =
                new NavigationCoordinationDependencyException(
                    message: "Navigation coordination dependency error occurred, contact support.",
                    innerException: timeoutNavigationCoordinationException);

            this.navigationOrchestrationServiceMock.Setup(service =>
                service.StopNavigationSessionAsync(someNavigationSessionId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<NavigationSession> stopNavigationSessionTask =
                this.navigationCoordinationService.StopNavigationSessionAsync(
                    someNavigationSessionId,
                    TestContext.Current.CancellationToken);

            NavigationCoordinationDependencyException actualNavigationCoordinationDependencyException =
                await Assert.ThrowsAsync<NavigationCoordinationDependencyException>(
                    stopNavigationSessionTask.AsTask);

            // then
            actualNavigationCoordinationDependencyException.Should().BeEquivalentTo(
                expectedNavigationCoordinationDependencyException);

            this.navigationOrchestrationServiceMock.Verify(service =>
                service.StopNavigationSessionAsync(someNavigationSessionId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationCoordinationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnStopAsync()
        {
            // given
            Guid someNavigationSessionId = Guid.NewGuid();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<NavigationSession> stopNavigationSessionTask =
                this.navigationCoordinationService.StopNavigationSessionAsync(
                    someNavigationSessionId,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                stopNavigationSessionTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnStopIfServiceErrorOccursAndLogItAsync()
        {
            // given
            Guid someNavigationSessionId = Guid.NewGuid();
            var serviceException = new Exception(GetRandomString());

            var failedNavigationCoordinationServiceException =
                new FailedNavigationCoordinationServiceException(
                    message: "Failed navigation coordination service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedNavigationCoordinationServiceException =
                new NavigationCoordinationServiceException(
                    message: "Navigation coordination service error occurred, contact support.",
                    innerException: failedNavigationCoordinationServiceException);

            this.navigationOrchestrationServiceMock.Setup(service =>
                service.StopNavigationSessionAsync(someNavigationSessionId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<NavigationSession> stopNavigationSessionTask =
                this.navigationCoordinationService.StopNavigationSessionAsync(
                    someNavigationSessionId,
                    TestContext.Current.CancellationToken);

            NavigationCoordinationServiceException actualNavigationCoordinationServiceException =
                await Assert.ThrowsAsync<NavigationCoordinationServiceException>(
                    stopNavigationSessionTask.AsTask);

            // then
            actualNavigationCoordinationServiceException.Should().BeEquivalentTo(
                expectedNavigationCoordinationServiceException);

            this.navigationOrchestrationServiceMock.Verify(service =>
                service.StopNavigationSessionAsync(someNavigationSessionId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationCoordinationServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
