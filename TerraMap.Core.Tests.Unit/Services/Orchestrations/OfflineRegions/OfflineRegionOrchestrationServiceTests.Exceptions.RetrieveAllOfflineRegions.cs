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
using TerraMap.Abstractions.OfflineRegions;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Orchestrations.OfflineRegions.Exceptions;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Orchestrations.OfflineRegions
{
    public partial class OfflineRegionOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveAllIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given

            var expectedOfflineRegionOrchestrationDependencyValidationException =
                new OfflineRegionOrchestrationDependencyValidationException(
                    message: "Offline region orchestration dependency validation error occurred, fix the " +
                        "errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.offlineRegionServiceMock.Setup(service =>
                service.RetrieveAllOfflineRegionsAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<List<OfflineRegion>> retrieveAllOfflineRegionsTask =
                this.offlineRegionOrchestrationService.RetrieveAllOfflineRegionsAsync(
                    TestContext.Current.CancellationToken);

            OfflineRegionOrchestrationDependencyValidationException
                actualOfflineRegionOrchestrationDependencyValidationException =
                await Assert.ThrowsAsync<OfflineRegionOrchestrationDependencyValidationException>(
                    retrieveAllOfflineRegionsTask.AsTask);

            // then
            actualOfflineRegionOrchestrationDependencyValidationException.Should().BeEquivalentTo(
                expectedOfflineRegionOrchestrationDependencyValidationException);

            this.offlineRegionServiceMock.Verify(service =>
                service.RetrieveAllOfflineRegionsAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOfflineRegionOrchestrationDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveAllIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given

            var expectedOfflineRegionOrchestrationDependencyException =
                new OfflineRegionOrchestrationDependencyException(
                    message: "Offline region orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.offlineRegionServiceMock.Setup(service =>
                service.RetrieveAllOfflineRegionsAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<OfflineRegion>> retrieveAllOfflineRegionsTask =
                this.offlineRegionOrchestrationService.RetrieveAllOfflineRegionsAsync(
                    TestContext.Current.CancellationToken);

            OfflineRegionOrchestrationDependencyException actualOfflineRegionOrchestrationDependencyException =
                await Assert.ThrowsAsync<OfflineRegionOrchestrationDependencyException>(
                    retrieveAllOfflineRegionsTask.AsTask);

            // then
            actualOfflineRegionOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedOfflineRegionOrchestrationDependencyException);

            this.offlineRegionServiceMock.Verify(service =>
                service.RetrieveAllOfflineRegionsAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOfflineRegionOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveAllIfTimeoutOccursAndLogItAsync()
        {
            // given
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutOfflineRegionOrchestrationException =
                new TimeoutOfflineRegionOrchestrationException(
                    message: "Failed offline region orchestration timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedOfflineRegionOrchestrationDependencyException =
                new OfflineRegionOrchestrationDependencyException(
                    message: "Offline region orchestration dependency error occurred, contact support.",
                    innerException: timeoutOfflineRegionOrchestrationException);

            this.offlineRegionServiceMock.Setup(service =>
                service.RetrieveAllOfflineRegionsAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<OfflineRegion>> retrieveAllOfflineRegionsTask =
                this.offlineRegionOrchestrationService.RetrieveAllOfflineRegionsAsync(
                    TestContext.Current.CancellationToken);

            OfflineRegionOrchestrationDependencyException actualOfflineRegionOrchestrationDependencyException =
                await Assert.ThrowsAsync<OfflineRegionOrchestrationDependencyException>(
                    retrieveAllOfflineRegionsTask.AsTask);

            // then
            actualOfflineRegionOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedOfflineRegionOrchestrationDependencyException);

            this.offlineRegionServiceMock.Verify(service =>
                service.RetrieveAllOfflineRegionsAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOfflineRegionOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAllAsync()
        {
            // given
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<List<OfflineRegion>> retrieveAllOfflineRegionsTask =
                this.offlineRegionOrchestrationService.RetrieveAllOfflineRegionsAsync(
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveAllOfflineRegionsTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveAllIfServiceErrorOccursAndLogItAsync()
        {
            // given
            var serviceException = new Exception(GetRandomString());

            var failedOfflineRegionOrchestrationServiceException =
                new FailedOfflineRegionOrchestrationServiceException(
                    message: "Failed offline region orchestration service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedOfflineRegionOrchestrationServiceException =
                new OfflineRegionOrchestrationServiceException(
                    message: "Offline region orchestration service error occurred, contact support.",
                    innerException: failedOfflineRegionOrchestrationServiceException);

            this.offlineRegionServiceMock.Setup(service =>
                service.RetrieveAllOfflineRegionsAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<OfflineRegion>> retrieveAllOfflineRegionsTask =
                this.offlineRegionOrchestrationService.RetrieveAllOfflineRegionsAsync(
                    TestContext.Current.CancellationToken);

            OfflineRegionOrchestrationServiceException actualOfflineRegionOrchestrationServiceException =
                await Assert.ThrowsAsync<OfflineRegionOrchestrationServiceException>(
                    retrieveAllOfflineRegionsTask.AsTask);

            // then
            actualOfflineRegionOrchestrationServiceException.Should().BeEquivalentTo(
                expectedOfflineRegionOrchestrationServiceException);

            this.offlineRegionServiceMock.Verify(service =>
                service.RetrieveAllOfflineRegionsAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOfflineRegionOrchestrationServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
