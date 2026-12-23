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
        public async Task ShouldThrowDependencyValidationExceptionOnStartIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            NavigationRequest someNavigationRequest = CreateRandomNavigationRequest();

            var expectedNavigationCoordinationDependencyValidationException =
                new NavigationCoordinationDependencyValidationException(
                    message: "Navigation coordination dependency validation error occurred, fix the " +
                        "errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.navigationOrchestrationServiceMock.Setup(service =>
                service.StartNavigationSessionAsync(someNavigationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<NavigationSession> startNavigationSessionTask =
                this.navigationCoordinationService.StartNavigationSessionAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationCoordinationDependencyValidationException
                actualNavigationCoordinationDependencyValidationException =
                await Assert.ThrowsAsync<NavigationCoordinationDependencyValidationException>(
                    startNavigationSessionTask.AsTask);

            // then
            actualNavigationCoordinationDependencyValidationException.Should().BeEquivalentTo(
                expectedNavigationCoordinationDependencyValidationException);

            this.navigationOrchestrationServiceMock.Verify(service =>
                service.StartNavigationSessionAsync(someNavigationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationCoordinationDependencyValidationException))),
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

            var expectedNavigationCoordinationDependencyException =
                new NavigationCoordinationDependencyException(
                    message: "Navigation coordination dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.navigationOrchestrationServiceMock.Setup(service =>
                service.StartNavigationSessionAsync(someNavigationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<NavigationSession> startNavigationSessionTask =
                this.navigationCoordinationService.StartNavigationSessionAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationCoordinationDependencyException actualNavigationCoordinationDependencyException =
                await Assert.ThrowsAsync<NavigationCoordinationDependencyException>(
                    startNavigationSessionTask.AsTask);

            // then
            actualNavigationCoordinationDependencyException.Should().BeEquivalentTo(
                expectedNavigationCoordinationDependencyException);

            this.navigationOrchestrationServiceMock.Verify(service =>
                service.StartNavigationSessionAsync(someNavigationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationCoordinationDependencyException))),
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
                service.StartNavigationSessionAsync(someNavigationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<NavigationSession> startNavigationSessionTask =
                this.navigationCoordinationService.StartNavigationSessionAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationCoordinationDependencyException actualNavigationCoordinationDependencyException =
                await Assert.ThrowsAsync<NavigationCoordinationDependencyException>(
                    startNavigationSessionTask.AsTask);

            // then
            actualNavigationCoordinationDependencyException.Should().BeEquivalentTo(
                expectedNavigationCoordinationDependencyException);

            this.navigationOrchestrationServiceMock.Verify(service =>
                service.StartNavigationSessionAsync(someNavigationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationCoordinationDependencyException))),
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
                this.navigationCoordinationService.StartNavigationSessionAsync(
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
                service.StartNavigationSessionAsync(someNavigationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<NavigationSession> startNavigationSessionTask =
                this.navigationCoordinationService.StartNavigationSessionAsync(
                    someNavigationRequest,
                    TestContext.Current.CancellationToken);

            NavigationCoordinationServiceException actualNavigationCoordinationServiceException =
                await Assert.ThrowsAsync<NavigationCoordinationServiceException>(
                    startNavigationSessionTask.AsTask);

            // then
            actualNavigationCoordinationServiceException.Should().BeEquivalentTo(
                expectedNavigationCoordinationServiceException);

            this.navigationOrchestrationServiceMock.Verify(service =>
                service.StartNavigationSessionAsync(someNavigationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedNavigationCoordinationServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
