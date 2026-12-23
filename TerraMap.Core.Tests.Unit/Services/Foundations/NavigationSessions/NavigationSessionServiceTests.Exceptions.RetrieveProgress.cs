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
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveProgressIfProviderRejectsAndLogItAsync()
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
                broker.GetNavigationProgressAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<NavigationProgress> retrieveNavigationProgressTask =
                this.navigationSessionService.RetrieveNavigationProgressAsync(
                    someNavigationSessionId,
                    TestContext.Current.CancellationToken);

            NavigationSessionDependencyValidationException actualNavigationSessionDependencyValidationException =
                await Assert.ThrowsAsync<NavigationSessionDependencyValidationException>(
                    retrieveNavigationProgressTask.AsTask);

            // then
            actualNavigationSessionDependencyValidationException.Should().BeEquivalentTo(
                expectedNavigationSessionDependencyValidationException);

            this.navigationBrokerMock.Verify(broker =>
                broker.GetNavigationProgressAsync(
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
        public async Task ShouldThrowDependencyExceptionOnRetrieveProgressIfProviderFailsAndLogItAsync(
            Exception providerException)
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
                broker.GetNavigationProgressAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<NavigationProgress> retrieveNavigationProgressTask =
                this.navigationSessionService.RetrieveNavigationProgressAsync(
                    someNavigationSessionId,
                    TestContext.Current.CancellationToken);

            NavigationSessionDependencyException actualNavigationSessionDependencyException =
                await Assert.ThrowsAsync<NavigationSessionDependencyException>(
                    retrieveNavigationProgressTask.AsTask);

            // then
            actualNavigationSessionDependencyException.Should().BeEquivalentTo(
                expectedNavigationSessionDependencyException);

            this.navigationBrokerMock.Verify(broker =>
                broker.GetNavigationProgressAsync(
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
        public async Task ShouldThrowDependencyExceptionOnRetrieveProgressIfTimeoutOccursAndLogItAsync()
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
                broker.GetNavigationProgressAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<NavigationProgress> retrieveNavigationProgressTask =
                this.navigationSessionService.RetrieveNavigationProgressAsync(
                    someNavigationSessionId,
                    TestContext.Current.CancellationToken);

            NavigationSessionDependencyException actualNavigationSessionDependencyException =
                await Assert.ThrowsAsync<NavigationSessionDependencyException>(
                    retrieveNavigationProgressTask.AsTask);

            // then
            actualNavigationSessionDependencyException.Should().BeEquivalentTo(
                expectedNavigationSessionDependencyException);

            this.navigationBrokerMock.Verify(broker =>
                broker.GetNavigationProgressAsync(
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
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveProgressAsync()
        {
            // given
            Guid someNavigationSessionId = Guid.NewGuid();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<NavigationProgress> retrieveNavigationProgressTask =
                this.navigationSessionService.RetrieveNavigationProgressAsync(
                    someNavigationSessionId,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveNavigationProgressTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveProgressIfServiceErrorOccursAndLogItAsync()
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
                broker.GetNavigationProgressAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<NavigationProgress> retrieveNavigationProgressTask =
                this.navigationSessionService.RetrieveNavigationProgressAsync(
                    someNavigationSessionId,
                    TestContext.Current.CancellationToken);

            NavigationSessionServiceException actualNavigationSessionServiceException =
                await Assert.ThrowsAsync<NavigationSessionServiceException>(
                    retrieveNavigationProgressTask.AsTask);

            // then
            actualNavigationSessionServiceException.Should().BeEquivalentTo(
                expectedNavigationSessionServiceException);

            this.navigationBrokerMock.Verify(broker =>
                broker.GetNavigationProgressAsync(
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
