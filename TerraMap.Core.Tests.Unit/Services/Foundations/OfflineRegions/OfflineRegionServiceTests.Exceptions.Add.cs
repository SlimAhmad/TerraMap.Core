// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.OfflineRegions;
using TerraMap.Core.Models.Services.Foundations.OfflineRegions.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.OfflineRegions
{
    public partial class OfflineRegionServiceTests
    {
        [Fact]
        public async Task ShouldThrowCriticalDependencyExceptionOnAddIfStorageErrorOccursAndLogItAsync()
        {
            // given
            OfflineRegion someOfflineRegion = CreateRandomOfflineRegion();
            var sqliteException = new SqliteException(GetRandomString(), errorCode: 10);

            var failedOfflineRegionDependencyException =
                new FailedOfflineRegionDependencyException(
                    message: "Failed offline region dependency error occurred, contact support.",
                    innerException: sqliteException,
                    data: sqliteException.Data);

            var expectedOfflineRegionDependencyException =
                new OfflineRegionDependencyException(
                    message: "Offline region dependency error occurred, contact support.",
                    innerException: failedOfflineRegionDependencyException);

            this.offlineRegionStorageBrokerMock.Setup(broker =>
                broker.InsertOrReplaceOfflineRegionAsync(
                    It.IsAny<OfflineRegion>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(sqliteException);

            // when
            ValueTask<OfflineRegion> addOfflineRegionTask =
                this.offlineRegionService.AddOfflineRegionAsync(
                    someOfflineRegion,
                    TestContext.Current.CancellationToken);

            OfflineRegionDependencyException actualOfflineRegionDependencyException =
                await Assert.ThrowsAsync<OfflineRegionDependencyException>(
                    addOfflineRegionTask.AsTask);

            // then
            actualOfflineRegionDependencyException.Should().BeEquivalentTo(
                expectedOfflineRegionDependencyException);

            this.offlineRegionStorageBrokerMock.Verify(broker =>
                broker.InsertOrReplaceOfflineRegionAsync(
                    It.IsAny<OfflineRegion>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedOfflineRegionDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnAddIfTimeoutOccursAndLogItAsync()
        {
            // given
            OfflineRegion someOfflineRegion = CreateRandomOfflineRegion();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutOfflineRegionException =
                new TimeoutOfflineRegionException(
                    message: "Failed offline region timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedOfflineRegionDependencyException =
                new OfflineRegionDependencyException(
                    message: "Offline region dependency error occurred, contact support.",
                    innerException: timeoutOfflineRegionException);

            this.offlineRegionStorageBrokerMock.Setup(broker =>
                broker.InsertOrReplaceOfflineRegionAsync(
                    It.IsAny<OfflineRegion>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<OfflineRegion> addOfflineRegionTask =
                this.offlineRegionService.AddOfflineRegionAsync(
                    someOfflineRegion,
                    TestContext.Current.CancellationToken);

            OfflineRegionDependencyException actualOfflineRegionDependencyException =
                await Assert.ThrowsAsync<OfflineRegionDependencyException>(
                    addOfflineRegionTask.AsTask);

            // then
            actualOfflineRegionDependencyException.Should().BeEquivalentTo(
                expectedOfflineRegionDependencyException);

            this.offlineRegionStorageBrokerMock.Verify(broker =>
                broker.InsertOrReplaceOfflineRegionAsync(
                    It.IsAny<OfflineRegion>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOfflineRegionDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnAddAsync()
        {
            // given
            OfflineRegion someOfflineRegion = CreateRandomOfflineRegion();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<OfflineRegion> addOfflineRegionTask =
                this.offlineRegionService.AddOfflineRegionAsync(
                    someOfflineRegion,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                addOfflineRegionTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnAddIfServiceErrorOccursAndLogItAsync()
        {
            // given
            OfflineRegion someOfflineRegion = CreateRandomOfflineRegion();
            var serviceException = new Exception(GetRandomString());

            var failedOfflineRegionServiceException =
                new FailedOfflineRegionServiceException(
                    message: "Failed offline region service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedOfflineRegionServiceException =
                new OfflineRegionServiceException(
                    message: "Offline region service error occurred, contact support.",
                    innerException: failedOfflineRegionServiceException);

            this.offlineRegionStorageBrokerMock.Setup(broker =>
                broker.InsertOrReplaceOfflineRegionAsync(
                    It.IsAny<OfflineRegion>(),
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<OfflineRegion> addOfflineRegionTask =
                this.offlineRegionService.AddOfflineRegionAsync(
                    someOfflineRegion,
                    TestContext.Current.CancellationToken);

            OfflineRegionServiceException actualOfflineRegionServiceException =
                await Assert.ThrowsAsync<OfflineRegionServiceException>(
                    addOfflineRegionTask.AsTask);

            // then
            actualOfflineRegionServiceException.Should().BeEquivalentTo(
                expectedOfflineRegionServiceException);

            this.offlineRegionStorageBrokerMock.Verify(broker =>
                broker.InsertOrReplaceOfflineRegionAsync(
                    It.IsAny<OfflineRegion>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOfflineRegionServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
