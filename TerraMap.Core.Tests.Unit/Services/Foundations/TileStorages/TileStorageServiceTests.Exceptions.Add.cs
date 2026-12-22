// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Foundations.TileStorages.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.TileStorages
{
    public partial class TileStorageServiceTests
    {
        [Fact]
        public async Task ShouldThrowCriticalDependencyExceptionOnAddIfSqliteErrorOccursAndLogItAsync()
        {
            // given
            Tile someTile = CreateRandomTile();
            var sqliteException = new SqliteException(GetRandomString(), errorCode: 14);

            var failedTileStorageDependencyException =
                new FailedTileStorageDependencyException(
                    message: "Failed tile storage dependency error occurred, contact support.",
                    innerException: sqliteException,
                    data: sqliteException.Data);

            var expectedTileStorageDependencyException =
                new TileStorageDependencyException(
                    message: "Tile storage dependency error occurred, contact support.",
                    innerException: failedTileStorageDependencyException);

            this.tileStorageBrokerMock.Setup(broker =>
                broker.InsertOrReplaceTileAsync(someTile, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(sqliteException);

            // when
            ValueTask<Tile> addTileTask =
                this.tileStorageService.AddTileAsync(
                    someTile,
                    TestContext.Current.CancellationToken);

            TileStorageDependencyException actualTileStorageDependencyException =
                await Assert.ThrowsAsync<TileStorageDependencyException>(
                    addTileTask.AsTask);

            // then
            actualTileStorageDependencyException.Should().BeEquivalentTo(
                expectedTileStorageDependencyException);

            this.tileStorageBrokerMock.Verify(broker =>
                broker.InsertOrReplaceTileAsync(someTile, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedTileStorageDependencyException))),
                        Times.Once);

            this.tileStorageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnAddIfTimeoutOccursAndLogItAsync()
        {
            // given
            Tile someTile = CreateRandomTile();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutTileStorageException =
                new TimeoutTileStorageException(
                    message: "Failed tile storage timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedTileStorageDependencyException =
                new TileStorageDependencyException(
                    message: "Tile storage dependency error occurred, contact support.",
                    innerException: timeoutTileStorageException);

            this.tileStorageBrokerMock.Setup(broker =>
                broker.InsertOrReplaceTileAsync(someTile, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Tile> addTileTask =
                this.tileStorageService.AddTileAsync(
                    someTile,
                    TestContext.Current.CancellationToken);

            TileStorageDependencyException actualTileStorageDependencyException =
                await Assert.ThrowsAsync<TileStorageDependencyException>(
                    addTileTask.AsTask);

            // then
            actualTileStorageDependencyException.Should().BeEquivalentTo(
                expectedTileStorageDependencyException);

            this.tileStorageBrokerMock.Verify(broker =>
                broker.InsertOrReplaceTileAsync(someTile, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTileStorageDependencyException))),
                        Times.Once);

            this.tileStorageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnAddAsync()
        {
            // given
            Tile someTile = CreateRandomTile();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<Tile> addTileTask =
                this.tileStorageService.AddTileAsync(someTile, cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(addTileTask.AsTask);
            this.tileStorageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnAddIfServiceErrorOccursAndLogItAsync()
        {
            // given
            Tile someTile = CreateRandomTile();
            var serviceException = new Exception(GetRandomString());

            var failedTileStorageServiceException =
                new FailedTileStorageServiceException(
                    message: "Failed tile storage service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedTileStorageServiceException =
                new TileStorageServiceException(
                    message: "Tile storage service error occurred, contact support.",
                    innerException: failedTileStorageServiceException);

            this.tileStorageBrokerMock.Setup(broker =>
                broker.InsertOrReplaceTileAsync(someTile, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Tile> addTileTask =
                this.tileStorageService.AddTileAsync(
                    someTile,
                    TestContext.Current.CancellationToken);

            TileStorageServiceException actualTileStorageServiceException =
                await Assert.ThrowsAsync<TileStorageServiceException>(
                    addTileTask.AsTask);

            // then
            actualTileStorageServiceException.Should().BeEquivalentTo(
                expectedTileStorageServiceException);

            this.tileStorageBrokerMock.Verify(broker =>
                broker.InsertOrReplaceTileAsync(someTile, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTileStorageServiceException))),
                        Times.Once);

            this.tileStorageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
