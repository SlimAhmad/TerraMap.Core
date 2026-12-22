// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Foundations.TileMemoryCaches.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.TileMemoryCaches
{
    public partial class TileMemoryCacheServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync()
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutTileMemoryCacheException =
                new TimeoutTileMemoryCacheException(
                    message: "Failed tile memory cache timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedTileMemoryCacheDependencyException =
                new TileMemoryCacheDependencyException(
                    message: "Tile memory cache dependency error occurred, contact support.",
                    innerException: timeoutTileMemoryCacheException);

            this.tileMemoryCacheBrokerMock.Setup(broker =>
                broker.GetTileAsync(someTileCoordinate, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.tileMemoryCacheService.RetrieveTileByCoordinateAsync(
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            TileMemoryCacheDependencyException actualTileMemoryCacheDependencyException =
                await Assert.ThrowsAsync<TileMemoryCacheDependencyException>(
                    retrieveTileTask.AsTask);

            // then
            actualTileMemoryCacheDependencyException.Should().BeEquivalentTo(
                expectedTileMemoryCacheDependencyException);

            this.tileMemoryCacheBrokerMock.Verify(broker =>
                broker.GetTileAsync(someTileCoordinate, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTileMemoryCacheDependencyException))),
                        Times.Once);

            this.tileMemoryCacheBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.tileMemoryCacheService.RetrieveTileByCoordinateAsync(someTileCoordinate, cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(retrieveTileTask.AsTask);
            this.tileMemoryCacheBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();
            var serviceException = new Exception(GetRandomString());

            var failedTileMemoryCacheServiceException =
                new FailedTileMemoryCacheServiceException(
                    message: "Failed tile memory cache service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedTileMemoryCacheServiceException =
                new TileMemoryCacheServiceException(
                    message: "Tile memory cache service error occurred, contact support.",
                    innerException: failedTileMemoryCacheServiceException);

            this.tileMemoryCacheBrokerMock.Setup(broker =>
                broker.GetTileAsync(someTileCoordinate, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.tileMemoryCacheService.RetrieveTileByCoordinateAsync(
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            TileMemoryCacheServiceException actualTileMemoryCacheServiceException =
                await Assert.ThrowsAsync<TileMemoryCacheServiceException>(
                    retrieveTileTask.AsTask);

            // then
            actualTileMemoryCacheServiceException.Should().BeEquivalentTo(
                expectedTileMemoryCacheServiceException);

            this.tileMemoryCacheBrokerMock.Verify(broker =>
                broker.GetTileAsync(someTileCoordinate, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTileMemoryCacheServiceException))),
                        Times.Once);

            this.tileMemoryCacheBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
