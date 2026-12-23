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
        public async Task ShouldThrowDependencyValidationExceptionOnStartIfProviderRejectsAndLogItAsync()
        {
            // given
            NavigationRequest someNavigationRequest = CreateRandomNavigationRequest();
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
                broker.StartNavigationSessionAsync(
                    It.IsAny<NavigationRequest>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<NavigationSession> startNavigationSessionTask =
                this.navigationSessionService.StartNavigationSessionAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationSessionDependencyValidationException actualNavigationSessionDependencyValidationException =
                await Assert.ThrowsAsync<NavigationSessionDependencyValidationException>(
                    startNavigationSessionTask.AsTask);

            // then
            actualNavigationSessionDependencyValidationException.Should().BeEquivalentTo(
                expectedNavigationSessionDependencyValidationException);

            this.navigationBrokerMock.Verify(broker =>
                broker.StartNavigationSessionAsync(
                    It.IsAny<NavigationRequest>(),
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
        public async Task ShouldThrowDependencyExceptionOnStartIfProviderFailsAndLogItAsync(Exception providerException)
        {
            // given
            NavigationRequest someNavigationRequest = CreateRandomNavigationRequest();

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
                broker.StartNavigationSessionAsync(
                    It.IsAny<NavigationRequest>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<NavigationSession> startNavigationSessionTask =
                this.navigationSessionService.StartNavigationSessionAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationSessionDependencyException actualNavigationSessionDependencyException =
                await Assert.ThrowsAsync<NavigationSessionDependencyException>(
                    startNavigationSessionTask.AsTask);

            // then
            actualNavigationSessionDependencyException.Should().BeEquivalentTo(
                expectedNavigationSessionDependencyException);

            this.navigationBrokerMock.Verify(broker =>
                broker.StartNavigationSessionAsync(
                    It.IsAny<NavigationRequest>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationSessionDependencyException))),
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
                broker.StartNavigationSessionAsync(
                    It.IsAny<NavigationRequest>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<NavigationSession> startNavigationSessionTask =
                this.navigationSessionService.StartNavigationSessionAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationSessionDependencyException actualNavigationSessionDependencyException =
                await Assert.ThrowsAsync<NavigationSessionDependencyException>(
                    startNavigationSessionTask.AsTask);

            // then
            actualNavigationSessionDependencyException.Should().BeEquivalentTo(
                expectedNavigationSessionDependencyException);

            this.navigationBrokerMock.Verify(broker =>
                broker.StartNavigationSessionAsync(
                    It.IsAny<NavigationRequest>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationSessionDependencyException))),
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
                this.navigationSessionService.StartNavigationSessionAsync(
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
                broker.StartNavigationSessionAsync(
                    It.IsAny<NavigationRequest>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<NavigationSession> startNavigationSessionTask =
                this.navigationSessionService.StartNavigationSessionAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationSessionServiceException actualNavigationSessionServiceException =
                await Assert.ThrowsAsync<NavigationSessionServiceException>(
                    startNavigationSessionTask.AsTask);

            // then
            actualNavigationSessionServiceException.Should().BeEquivalentTo(
                expectedNavigationSessionServiceException);

            this.navigationBrokerMock.Verify(broker =>
                broker.StartNavigationSessionAsync(
                    It.IsAny<NavigationRequest>(),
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
