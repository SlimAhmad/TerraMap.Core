// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Markers.Models.Services.Orchestrations.Routes.Exceptions;
using Xeptions;

namespace TerraMap.Markers.Tests.Unit.Services.Orchestrations.Routes
{
    public partial class RouteOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRemoveRouteByMarkerIdIfCancellationRequestedAsync()
        {
            // given
            string someId = GetRandomString();
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask actualTask =
                this.routeOrchestrationService.RemoveRouteByMarkerIdAsync(someId, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(actualTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRemoveRouteByMarkerIdIfTimeoutOccursAndLogItAsync()
        {
            // given
            string someId = GetRandomString();
            var timeoutException = new TimeoutException("The dependency operation timed out.");

            this.routeProgressServiceMock.Setup(service =>
                service.RemoveRouteByMarkerIdAsync(someId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(new OperationCanceledException());

            var timeoutRouteOrchestrationException =
                new TimeoutRouteOrchestrationException(
                    message: "Failed route orchestration timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedRouteOrchestrationDependencyException =
                new RouteOrchestrationDependencyException(
                    message: "Route orchestration dependency error occurred, contact support.",
                    innerException: timeoutRouteOrchestrationException);

            // when
            ValueTask actualTask =
                this.routeOrchestrationService.RemoveRouteByMarkerIdAsync(
                    someId,
                    TestContext.Current.CancellationToken);

            RouteOrchestrationDependencyException actualRouteOrchestrationDependencyException =
                await Assert.ThrowsAsync<RouteOrchestrationDependencyException>(actualTask.AsTask);

            // then
            actualRouteOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedRouteOrchestrationDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteOrchestrationDependencyException))),
                        Times.Once);

            this.routeProgressServiceMock.Verify(service =>
                service.RemoveRouteByMarkerIdAsync(someId, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRemoveRouteByMarkerIdIfServiceErrorOccursAndLogItAsync()
        {
            // given
            string someId = GetRandomString();
            var serviceException = new Exception(GetRandomString());

            this.routeProgressServiceMock.Setup(service =>
                service.RemoveRouteByMarkerIdAsync(someId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            var failedRouteOrchestrationServiceException =
                new FailedRouteOrchestrationServiceException(
                    message: "Failed route orchestration service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedRouteOrchestrationServiceException =
                new RouteOrchestrationServiceException(
                    message: "Route orchestration service error occurred, contact support.",
                    innerException: failedRouteOrchestrationServiceException);

            // when
            ValueTask actualTask =
                this.routeOrchestrationService.RemoveRouteByMarkerIdAsync(
                    someId,
                    TestContext.Current.CancellationToken);

            RouteOrchestrationServiceException actualRouteOrchestrationServiceException =
                await Assert.ThrowsAsync<RouteOrchestrationServiceException>(actualTask.AsTask);

            // then
            actualRouteOrchestrationServiceException.Should().BeEquivalentTo(
                expectedRouteOrchestrationServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteOrchestrationServiceException))),
                        Times.Once);

            this.routeProgressServiceMock.Verify(service =>
                service.RemoveRouteByMarkerIdAsync(someId, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task ShouldThrowDependencyValidationExceptionOnRemoveRouteByMarkerIdIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            string someId = GetRandomString();

            this.routeProgressServiceMock.Setup(service =>
                service.RemoveRouteByMarkerIdAsync(someId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            var expectedRouteOrchestrationDependencyValidationException =
                new RouteOrchestrationDependencyValidationException(
                    message: "Route orchestration dependency validation error occurred, fix the errors and try again.",
                    innerException: dependencyException.InnerException as Xeption);

            // when
            ValueTask actualTask =
                this.routeOrchestrationService.RemoveRouteByMarkerIdAsync(
                    someId,
                    TestContext.Current.CancellationToken);

            RouteOrchestrationDependencyValidationException actualRouteOrchestrationDependencyValidationException =
                await Assert.ThrowsAsync<RouteOrchestrationDependencyValidationException>(actualTask.AsTask);

            // then
            actualRouteOrchestrationDependencyValidationException.Should().BeEquivalentTo(
                expectedRouteOrchestrationDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteOrchestrationDependencyValidationException))),
                        Times.Once);

            this.routeProgressServiceMock.Verify(service =>
                service.RemoveRouteByMarkerIdAsync(someId, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRemoveRouteByMarkerIdIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            string someId = GetRandomString();

            this.routeProgressServiceMock.Setup(service =>
                service.RemoveRouteByMarkerIdAsync(someId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            var expectedRouteOrchestrationDependencyException =
                new RouteOrchestrationDependencyException(
                    message: "Route orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            // when
            ValueTask actualTask =
                this.routeOrchestrationService.RemoveRouteByMarkerIdAsync(
                    someId,
                    TestContext.Current.CancellationToken);

            RouteOrchestrationDependencyException actualRouteOrchestrationDependencyException =
                await Assert.ThrowsAsync<RouteOrchestrationDependencyException>(actualTask.AsTask);

            // then
            actualRouteOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedRouteOrchestrationDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRouteOrchestrationDependencyException))),
                        Times.Once);

            this.routeProgressServiceMock.Verify(service =>
                service.RemoveRouteByMarkerIdAsync(someId, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
