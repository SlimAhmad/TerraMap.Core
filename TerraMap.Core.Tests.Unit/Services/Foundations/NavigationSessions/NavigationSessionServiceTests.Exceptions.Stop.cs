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
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnStopIfProviderRejectsAndLogItAsync()
        {
            // given
            Guid someNavigationSessionId = Guid.NewGuid();
            var providerException = new FakeNavigationProviderValidationException(GetRandomString());

            var rejectedNavigationSessionException =
                new RejectedNavigationSessionException(
                    message: "Navigation request was rejected by the provider, fix the errors and try again.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedNavigationSessionDependencyValidationException =
                new NavigationSessionDependencyValidationException(
                    message: "Navigation session dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedNavigationSessionException);

            this.navigationBrokerMock.Setup(broker =>
                broker.StopNavigationSessionAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<NavigationSession> stopNavigationSessionTask =
                this.navigationSessionService.StopNavigationSessionAsync(
                    someNavigationSessionId,
                    TestContext.Current.CancellationToken);

            NavigationSessionDependencyValidationException actualNavigationSessionDependencyValidationException =
                await Assert.ThrowsAsync<NavigationSessionDependencyValidationException>(
                    stopNavigationSessionTask.AsTask);

            // then
            actualNavigationSessionDependencyValidationException.Should().BeEquivalentTo(
                expectedNavigationSessionDependencyValidationException);

            this.navigationBrokerMock.Verify(broker =>
                broker.StopNavigationSessionAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationSessionDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ProviderExceptions))]
        public async Task ShouldThrowDependencyExceptionOnStopIfProviderFailsAndLogItAsync(Exception providerException)
        {
            // given
            Guid someNavigationSessionId = Guid.NewGuid();

            var failedNavigationSessionDependencyException =
                new FailedNavigationSessionDependencyException(
                    message: "Failed navigation session dependency error occurred, contact support.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedNavigationSessionDependencyException =
                new NavigationSessionDependencyException(
                    message: "Navigation session dependency error occurred, contact support.",
                    innerException: failedNavigationSessionDependencyException);

            this.navigationBrokerMock.Setup(broker =>
                broker.StopNavigationSessionAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<NavigationSession> stopNavigationSessionTask =
                this.navigationSessionService.StopNavigationSessionAsync(
                    someNavigationSessionId,
                    TestContext.Current.CancellationToken);

            NavigationSessionDependencyException actualNavigationSessionDependencyException =
                await Assert.ThrowsAsync<NavigationSessionDependencyException>(
                    stopNavigationSessionTask.AsTask);

            // then
            actualNavigationSessionDependencyException.Should().BeEquivalentTo(
                expectedNavigationSessionDependencyException);

            this.navigationBrokerMock.Verify(broker =>
                broker.StopNavigationSessionAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationSessionDependencyException))),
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

            var timeoutNavigationSessionException =
                new TimeoutNavigationSessionException(
                    message: "Failed navigation session timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedNavigationSessionDependencyException =
                new NavigationSessionDependencyException(
                    message: "Navigation session dependency error occurred, contact support.",
                    innerException: timeoutNavigationSessionException);

            this.navigationBrokerMock.Setup(broker =>
                broker.StopNavigationSessionAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<NavigationSession> stopNavigationSessionTask =
                this.navigationSessionService.StopNavigationSessionAsync(
                    someNavigationSessionId,
                    TestContext.Current.CancellationToken);

            NavigationSessionDependencyException actualNavigationSessionDependencyException =
                await Assert.ThrowsAsync<NavigationSessionDependencyException>(
                    stopNavigationSessionTask.AsTask);

            // then
            actualNavigationSessionDependencyException.Should().BeEquivalentTo(
                expectedNavigationSessionDependencyException);

            this.navigationBrokerMock.Verify(broker =>
                broker.StopNavigationSessionAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationSessionDependencyException))),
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
                this.navigationSessionService.StopNavigationSessionAsync(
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

            var failedNavigationSessionServiceException =
                new FailedNavigationSessionServiceException(
                    message: "Failed navigation session service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedNavigationSessionServiceException =
                new NavigationSessionServiceException(
                    message: "Navigation session service error occurred, contact support.",
                    innerException: failedNavigationSessionServiceException);

            this.navigationBrokerMock.Setup(broker =>
                broker.StopNavigationSessionAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<NavigationSession> stopNavigationSessionTask =
                this.navigationSessionService.StopNavigationSessionAsync(
                    someNavigationSessionId,
                    TestContext.Current.CancellationToken);

            NavigationSessionServiceException actualNavigationSessionServiceException =
                await Assert.ThrowsAsync<NavigationSessionServiceException>(
                    stopNavigationSessionTask.AsTask);

            // then
            actualNavigationSessionServiceException.Should().BeEquivalentTo(
                expectedNavigationSessionServiceException);

            this.navigationBrokerMock.Verify(broker =>
                broker.StopNavigationSessionAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationSessionServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
