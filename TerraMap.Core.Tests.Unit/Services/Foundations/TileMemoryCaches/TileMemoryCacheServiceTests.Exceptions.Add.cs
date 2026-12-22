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
        public async Task ShouldThrowDependencyExceptionOnAddIfTimeoutOccursAndLogItAsync()
        {
            // given
            Tile someTile = CreateRandomTile();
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
                broker.SetTileAsync(someTile, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Tile> addTileTask =
                this.tileMemoryCacheService.AddTileAsync(
                    someTile,
                    TestContext.Current.CancellationToken);

            TileMemoryCacheDependencyException actualTileMemoryCacheDependencyException =
                await Assert.ThrowsAsync<TileMemoryCacheDependencyException>(
                    addTileTask.AsTask);

            // then
            actualTileMemoryCacheDependencyException.Should().BeEquivalentTo(
                expectedTileMemoryCacheDependencyException);

            this.tileMemoryCacheBrokerMock.Verify(broker =>
                broker.SetTileAsync(someTile, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTileMemoryCacheDependencyException))),
                        Times.Once);

            this.tileMemoryCacheBrokerMock.VerifyNoOtherCalls();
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
                this.tileMemoryCacheService.AddTileAsync(someTile, cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(addTileTask.AsTask);
            this.tileMemoryCacheBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnAddIfServiceErrorOccursAndLogItAsync()
        {
            // given
            Tile someTile = CreateRandomTile();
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
                broker.SetTileAsync(someTile, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Tile> addTileTask =
                this.tileMemoryCacheService.AddTileAsync(
                    someTile,
                    TestContext.Current.CancellationToken);

            TileMemoryCacheServiceException actualTileMemoryCacheServiceException =
                await Assert.ThrowsAsync<TileMemoryCacheServiceException>(
                    addTileTask.AsTask);

            // then
            actualTileMemoryCacheServiceException.Should().BeEquivalentTo(
                expectedTileMemoryCacheServiceException);

            this.tileMemoryCacheBrokerMock.Verify(broker =>
                broker.SetTileAsync(someTile, It.IsAny<CancellationToken>()),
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
