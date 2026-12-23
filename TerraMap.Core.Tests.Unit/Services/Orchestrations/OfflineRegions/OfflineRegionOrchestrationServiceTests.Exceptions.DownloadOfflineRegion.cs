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
        public async Task ShouldThrowDependencyValidationExceptionOnDownloadIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            OfflineRegion someOfflineRegion = CreateRandomOfflineRegion();
            IProgress<OfflineRegion> someProgress = new Progress<OfflineRegion>();

            var expectedOfflineRegionOrchestrationDependencyValidationException =
                new OfflineRegionOrchestrationDependencyValidationException(
                    message: "Offline region orchestration dependency validation error occurred, fix the " +
                        "errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.tileServiceMock.Setup(service =>
                service.RetrieveTileCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<OfflineRegion> downloadOfflineRegionTask =
                this.offlineRegionOrchestrationService.DownloadOfflineRegionAsync(
                    someOfflineRegion,
                    someProgress,
                    TestContext.Current.CancellationToken);

            OfflineRegionOrchestrationDependencyValidationException
                actualOfflineRegionOrchestrationDependencyValidationException =
                await Assert.ThrowsAsync<OfflineRegionOrchestrationDependencyValidationException>(
                    downloadOfflineRegionTask.AsTask);

            // then
            actualOfflineRegionOrchestrationDependencyValidationException.Should().BeEquivalentTo(
                expectedOfflineRegionOrchestrationDependencyValidationException);

            this.tileServiceMock.Verify(service =>
                service.RetrieveTileCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOfflineRegionOrchestrationDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnDownloadIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            OfflineRegion someOfflineRegion = CreateRandomOfflineRegion();
            IProgress<OfflineRegion> someProgress = new Progress<OfflineRegion>();

            var expectedOfflineRegionOrchestrationDependencyException =
                new OfflineRegionOrchestrationDependencyException(
                    message: "Offline region orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.tileServiceMock.Setup(service =>
                service.RetrieveTileCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<OfflineRegion> downloadOfflineRegionTask =
                this.offlineRegionOrchestrationService.DownloadOfflineRegionAsync(
                    someOfflineRegion,
                    someProgress,
                    TestContext.Current.CancellationToken);

            OfflineRegionOrchestrationDependencyException actualOfflineRegionOrchestrationDependencyException =
                await Assert.ThrowsAsync<OfflineRegionOrchestrationDependencyException>(
                    downloadOfflineRegionTask.AsTask);

            // then
            actualOfflineRegionOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedOfflineRegionOrchestrationDependencyException);

            this.tileServiceMock.Verify(service =>
                service.RetrieveTileCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOfflineRegionOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnDownloadIfTimeoutOccursAndLogItAsync()
        {
            // given
            OfflineRegion someOfflineRegion = CreateRandomOfflineRegion();
            IProgress<OfflineRegion> someProgress = new Progress<OfflineRegion>();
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

            this.tileServiceMock.Setup(service =>
                service.RetrieveTileCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<OfflineRegion> downloadOfflineRegionTask =
                this.offlineRegionOrchestrationService.DownloadOfflineRegionAsync(
                    someOfflineRegion,
                    someProgress,
                    TestContext.Current.CancellationToken);

            OfflineRegionOrchestrationDependencyException actualOfflineRegionOrchestrationDependencyException =
                await Assert.ThrowsAsync<OfflineRegionOrchestrationDependencyException>(
                    downloadOfflineRegionTask.AsTask);

            // then
            actualOfflineRegionOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedOfflineRegionOrchestrationDependencyException);

            this.tileServiceMock.Verify(service =>
                service.RetrieveTileCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOfflineRegionOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnDownloadAsync()
        {
            // given
            OfflineRegion someOfflineRegion = CreateRandomOfflineRegion();
            IProgress<OfflineRegion> someProgress = new Progress<OfflineRegion>();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<OfflineRegion> downloadOfflineRegionTask =
                this.offlineRegionOrchestrationService.DownloadOfflineRegionAsync(
                    someOfflineRegion,
                    someProgress,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                downloadOfflineRegionTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnDownloadIfServiceErrorOccursAndLogItAsync()
        {
            // given
            OfflineRegion someOfflineRegion = CreateRandomOfflineRegion();
            IProgress<OfflineRegion> someProgress = new Progress<OfflineRegion>();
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

            this.tileServiceMock.Setup(service =>
                service.RetrieveTileCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<OfflineRegion> downloadOfflineRegionTask =
                this.offlineRegionOrchestrationService.DownloadOfflineRegionAsync(
                    someOfflineRegion,
                    someProgress,
                    TestContext.Current.CancellationToken);

            OfflineRegionOrchestrationServiceException actualOfflineRegionOrchestrationServiceException =
                await Assert.ThrowsAsync<OfflineRegionOrchestrationServiceException>(
                    downloadOfflineRegionTask.AsTask);

            // then
            actualOfflineRegionOrchestrationServiceException.Should().BeEquivalentTo(
                expectedOfflineRegionOrchestrationServiceException);

            this.tileServiceMock.Verify(service =>
                service.RetrieveTileCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOfflineRegionOrchestrationServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
