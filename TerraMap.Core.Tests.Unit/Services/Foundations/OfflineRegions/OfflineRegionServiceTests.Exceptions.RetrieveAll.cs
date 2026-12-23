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
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrieveAllIfStorageErrorOccursAndLogItAsync()
        {
            // given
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
                broker.SelectAllOfflineRegionsAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(sqliteException);

            // when
            ValueTask<List<OfflineRegion>> retrieveAllOfflineRegionsTask =
                this.offlineRegionService.RetrieveAllOfflineRegionsAsync(
                    TestContext.Current.CancellationToken);

            OfflineRegionDependencyException actualOfflineRegionDependencyException =
                await Assert.ThrowsAsync<OfflineRegionDependencyException>(
                    retrieveAllOfflineRegionsTask.AsTask);

            // then
            actualOfflineRegionDependencyException.Should().BeEquivalentTo(
                expectedOfflineRegionDependencyException);

            this.offlineRegionStorageBrokerMock.Verify(broker =>
                broker.SelectAllOfflineRegionsAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedOfflineRegionDependencyException))),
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
                broker.SelectAllOfflineRegionsAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<OfflineRegion>> retrieveAllOfflineRegionsTask =
                this.offlineRegionService.RetrieveAllOfflineRegionsAsync(
                    TestContext.Current.CancellationToken);

            OfflineRegionDependencyException actualOfflineRegionDependencyException =
                await Assert.ThrowsAsync<OfflineRegionDependencyException>(
                    retrieveAllOfflineRegionsTask.AsTask);

            // then
            actualOfflineRegionDependencyException.Should().BeEquivalentTo(
                expectedOfflineRegionDependencyException);

            this.offlineRegionStorageBrokerMock.Verify(broker =>
                broker.SelectAllOfflineRegionsAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOfflineRegionDependencyException))),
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
                this.offlineRegionService.RetrieveAllOfflineRegionsAsync(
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
                broker.SelectAllOfflineRegionsAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<OfflineRegion>> retrieveAllOfflineRegionsTask =
                this.offlineRegionService.RetrieveAllOfflineRegionsAsync(
                    TestContext.Current.CancellationToken);

            OfflineRegionServiceException actualOfflineRegionServiceException =
                await Assert.ThrowsAsync<OfflineRegionServiceException>(
                    retrieveAllOfflineRegionsTask.AsTask);

            // then
            actualOfflineRegionServiceException.Should().BeEquivalentTo(
                expectedOfflineRegionServiceException);

            this.offlineRegionStorageBrokerMock.Verify(broker =>
                broker.SelectAllOfflineRegionsAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOfflineRegionServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
