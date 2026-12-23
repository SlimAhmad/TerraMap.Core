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
using TerraMap.Core.Models.Services.Processings.NavigationSessions.Exceptions;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Processings.NavigationSessions
{
    public partial class NavigationSessionProcessingServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task ShouldThrowDependencyValidationExceptionOnStopIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            Guid someNavigationSessionId = Guid.NewGuid();

            var expectedNavigationSessionProcessingDependencyValidationException =
                new NavigationSessionProcessingDependencyValidationException(
                    message: "Navigation session processing dependency validation error occurred, fix " +
                        "the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.navigationSessionServiceMock.Setup(service =>
                service.StopNavigationSessionAsync(someNavigationSessionId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<NavigationSession> stopNavigationSessionTask =
                this.navigationSessionProcessingService.StopNavigationSessionAsync(
                    someNavigationSessionId,
                    TestContext.Current.CancellationToken);

            NavigationSessionProcessingDependencyValidationException
                actualNavigationSessionProcessingDependencyValidationException =
                await Assert.ThrowsAsync<NavigationSessionProcessingDependencyValidationException>(
                    stopNavigationSessionTask.AsTask);

            // then
            actualNavigationSessionProcessingDependencyValidationException.Should().BeEquivalentTo(
                expectedNavigationSessionProcessingDependencyValidationException);

            this.navigationSessionServiceMock.Verify(service =>
                service.StopNavigationSessionAsync(someNavigationSessionId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationSessionProcessingDependencyValidationException))),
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

            var expectedNavigationSessionProcessingDependencyException =
                new NavigationSessionProcessingDependencyException(
                    message: "Navigation session processing dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.navigationSessionServiceMock.Setup(service =>
                service.StopNavigationSessionAsync(someNavigationSessionId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<NavigationSession> stopNavigationSessionTask =
                this.navigationSessionProcessingService.StopNavigationSessionAsync(
                    someNavigationSessionId,
                    TestContext.Current.CancellationToken);

            NavigationSessionProcessingDependencyException actualNavigationSessionProcessingDependencyException =
                await Assert.ThrowsAsync<NavigationSessionProcessingDependencyException>(
                    stopNavigationSessionTask.AsTask);

            // then
            actualNavigationSessionProcessingDependencyException.Should().BeEquivalentTo(
                expectedNavigationSessionProcessingDependencyException);

            this.navigationSessionServiceMock.Verify(service =>
                service.StopNavigationSessionAsync(someNavigationSessionId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationSessionProcessingDependencyException))),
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

            var timeoutNavigationSessionProcessingException =
                new TimeoutNavigationSessionProcessingException(
                    message: "Failed navigation session processing timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedNavigationSessionProcessingDependencyException =
                new NavigationSessionProcessingDependencyException(
                    message: "Navigation session processing dependency error occurred, contact support.",
                    innerException: timeoutNavigationSessionProcessingException);

            this.navigationSessionServiceMock.Setup(service =>
                service.StopNavigationSessionAsync(someNavigationSessionId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<NavigationSession> stopNavigationSessionTask =
                this.navigationSessionProcessingService.StopNavigationSessionAsync(
                    someNavigationSessionId,
                    TestContext.Current.CancellationToken);

            NavigationSessionProcessingDependencyException actualNavigationSessionProcessingDependencyException =
                await Assert.ThrowsAsync<NavigationSessionProcessingDependencyException>(
                    stopNavigationSessionTask.AsTask);

            // then
            actualNavigationSessionProcessingDependencyException.Should().BeEquivalentTo(
                expectedNavigationSessionProcessingDependencyException);

            this.navigationSessionServiceMock.Verify(service =>
                service.StopNavigationSessionAsync(someNavigationSessionId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationSessionProcessingDependencyException))),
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
                this.navigationSessionProcessingService.StopNavigationSessionAsync(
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

            var failedNavigationSessionProcessingServiceException =
                new FailedNavigationSessionProcessingServiceException(
                    message: "Failed navigation session processing service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedNavigationSessionProcessingServiceException =
                new NavigationSessionProcessingServiceException(
                    message: "Navigation session processing service error occurred, contact support.",
                    innerException: failedNavigationSessionProcessingServiceException);

            this.navigationSessionServiceMock.Setup(service =>
                service.StopNavigationSessionAsync(someNavigationSessionId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<NavigationSession> stopNavigationSessionTask =
                this.navigationSessionProcessingService.StopNavigationSessionAsync(
                    someNavigationSessionId,
                    TestContext.Current.CancellationToken);

            NavigationSessionProcessingServiceException actualNavigationSessionProcessingServiceException =
                await Assert.ThrowsAsync<NavigationSessionProcessingServiceException>(
                    stopNavigationSessionTask.AsTask);

            // then
            actualNavigationSessionProcessingServiceException.Should().BeEquivalentTo(
                expectedNavigationSessionProcessingServiceException);

            this.navigationSessionServiceMock.Verify(service =>
                service.StopNavigationSessionAsync(someNavigationSessionId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationSessionProcessingServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
