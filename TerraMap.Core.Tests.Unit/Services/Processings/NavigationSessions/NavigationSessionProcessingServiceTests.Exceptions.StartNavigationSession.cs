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
        public async Task ShouldThrowDependencyValidationExceptionOnStartIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            NavigationRequest someNavigationRequest = CreateRandomNavigationRequest();

            var expectedNavigationSessionProcessingDependencyValidationException =
                new NavigationSessionProcessingDependencyValidationException(
                    message: "Navigation session processing dependency validation error occurred, fix " +
                        "the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.navigationSessionServiceMock.Setup(service =>
                service.StartNavigationSessionAsync(someNavigationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<NavigationSession> startNavigationSessionTask =
                this.navigationSessionProcessingService.StartNavigationSessionAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationSessionProcessingDependencyValidationException
                actualNavigationSessionProcessingDependencyValidationException =
                await Assert.ThrowsAsync<NavigationSessionProcessingDependencyValidationException>(
                    startNavigationSessionTask.AsTask);

            // then
            actualNavigationSessionProcessingDependencyValidationException.Should().BeEquivalentTo(
                expectedNavigationSessionProcessingDependencyValidationException);

            this.navigationSessionServiceMock.Verify(service =>
                service.StartNavigationSessionAsync(someNavigationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationSessionProcessingDependencyValidationException))),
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

            var expectedNavigationSessionProcessingDependencyException =
                new NavigationSessionProcessingDependencyException(
                    message: "Navigation session processing dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.navigationSessionServiceMock.Setup(service =>
                service.StartNavigationSessionAsync(someNavigationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<NavigationSession> startNavigationSessionTask =
                this.navigationSessionProcessingService.StartNavigationSessionAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationSessionProcessingDependencyException actualNavigationSessionProcessingDependencyException =
                await Assert.ThrowsAsync<NavigationSessionProcessingDependencyException>(
                    startNavigationSessionTask.AsTask);

            // then
            actualNavigationSessionProcessingDependencyException.Should().BeEquivalentTo(
                expectedNavigationSessionProcessingDependencyException);

            this.navigationSessionServiceMock.Verify(service =>
                service.StartNavigationSessionAsync(someNavigationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationSessionProcessingDependencyException))),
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
                service.StartNavigationSessionAsync(someNavigationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<NavigationSession> startNavigationSessionTask =
                this.navigationSessionProcessingService.StartNavigationSessionAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationSessionProcessingDependencyException actualNavigationSessionProcessingDependencyException =
                await Assert.ThrowsAsync<NavigationSessionProcessingDependencyException>(
                    startNavigationSessionTask.AsTask);

            // then
            actualNavigationSessionProcessingDependencyException.Should().BeEquivalentTo(
                expectedNavigationSessionProcessingDependencyException);

            this.navigationSessionServiceMock.Verify(service =>
                service.StartNavigationSessionAsync(someNavigationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationSessionProcessingDependencyException))),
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
                this.navigationSessionProcessingService.StartNavigationSessionAsync(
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
                service.StartNavigationSessionAsync(someNavigationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<NavigationSession> startNavigationSessionTask =
                this.navigationSessionProcessingService.StartNavigationSessionAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationSessionProcessingServiceException actualNavigationSessionProcessingServiceException =
                await Assert.ThrowsAsync<NavigationSessionProcessingServiceException>(
                    startNavigationSessionTask.AsTask);

            // then
            actualNavigationSessionProcessingServiceException.Should().BeEquivalentTo(
                expectedNavigationSessionProcessingServiceException);

            this.navigationSessionServiceMock.Verify(service =>
                service.StartNavigationSessionAsync(someNavigationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationSessionProcessingServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
