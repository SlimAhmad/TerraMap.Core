// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Tiles;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Orchestrations.Tiles
{
    public partial class TileOrchestrationServiceTests
    {
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ShouldRetrieveTileFromMemoryCacheIfTileIsFreshAsync(bool isDated)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            DateTimeOffset currentDate = GetRandomDateTimeOffset();
            TileCoordinate inputTileCoordinate = CreateRandomTileCoordinate();
            DateTimeOffset? expiresDate = isDated ? currentDate.AddDays(1) : null;
            Tile cachedTile = CreateRandomTile(inputTileCoordinate, expiresDate);
            Tile expectedTile = cachedTile.DeepClone();
            SetupCurrentDate(currentDate);
            SetupMemoryCache(inputTileCoordinate, cachedTile);

            // when
            Tile actualTile =
                await this.tileOrchestrationService.RetrieveTileAsync(
                    inputTileCoordinate,
                    cancellationToken);

            // then
            actualTile.Should().BeEquivalentTo(expectedTile);
            VerifyMemoryCacheRead(inputTileCoordinate);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveTileFromStorageIfCachedTileIsExpiredAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            DateTimeOffset currentDate = GetRandomDateTimeOffset();
            TileCoordinate inputTileCoordinate = CreateRandomTileCoordinate();
            Tile expiredTile = CreateRandomTile(inputTileCoordinate, expiresDate: currentDate);
            Tile storedTile = CreateRandomTile(inputTileCoordinate, expiresDate: currentDate.AddDays(1));
            Tile expectedTile = storedTile.DeepClone();
            SetupCurrentDate(currentDate);
            SetupMemoryCache(inputTileCoordinate, expiredTile);
            SetupStorage(inputTileCoordinate, storedTile);
            SetupProvider(inputTileCoordinate, tile: null, isPersistentCachingAllowed: true);

            // when
            Tile actualTile =
                await this.tileOrchestrationService.RetrieveTileAsync(
                    inputTileCoordinate,
                    cancellationToken);

            // then
            actualTile.Should().BeEquivalentTo(expectedTile);
            VerifyMemoryCacheRead(inputTileCoordinate);
            VerifyStorageRead(inputTileCoordinate);
            VerifyMemoryCacheWrite(storedTile);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveTileFromProviderIfStoredTileIsExpiredAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            DateTimeOffset currentDate = GetRandomDateTimeOffset();
            TileCoordinate inputTileCoordinate = CreateRandomTileCoordinate();
            Tile expiredTile = CreateRandomTile(inputTileCoordinate, expiresDate: currentDate.AddDays(-1));
            Tile providedTile = CreateRandomTile(inputTileCoordinate, expiresDate: currentDate.AddDays(1));
            Tile expectedTile = providedTile.DeepClone();
            SetupCurrentDate(currentDate);
            SetupMemoryCache(inputTileCoordinate, maybeTile: null);
            SetupStorage(inputTileCoordinate, expiredTile);
            SetupProvider(inputTileCoordinate, providedTile, isPersistentCachingAllowed: true);

            // when
            Tile actualTile =
                await this.tileOrchestrationService.RetrieveTileAsync(
                    inputTileCoordinate,
                    cancellationToken);

            // then
            actualTile.Should().BeEquivalentTo(expectedTile);
            VerifyMemoryCacheRead(inputTileCoordinate);
            VerifyStorageRead(inputTileCoordinate);
            VerifyProviderCall(inputTileCoordinate);
            VerifyMemoryCacheWrite(providedTile);
            VerifyStorageWrite(providedTile);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldNotStoreTileIfTileHasNoExpiresDateAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            DateTimeOffset currentDate = GetRandomDateTimeOffset();
            TileCoordinate inputTileCoordinate = CreateRandomTileCoordinate();
            Tile providedTile = CreateRandomTile(inputTileCoordinate, expiresDate: null);
            Tile expectedTile = providedTile.DeepClone();
            SetupCurrentDate(currentDate);
            SetupMemoryCache(inputTileCoordinate, maybeTile: null);
            SetupStorage(inputTileCoordinate, maybeTile: null);
            SetupProvider(inputTileCoordinate, providedTile, isPersistentCachingAllowed: true);

            // when
            Tile actualTile =
                await this.tileOrchestrationService.RetrieveTileAsync(
                    inputTileCoordinate,
                    cancellationToken);

            // then
            actualTile.Should().BeEquivalentTo(expectedTile);
            VerifyMemoryCacheRead(inputTileCoordinate);
            VerifyStorageRead(inputTileCoordinate);
            VerifyProviderCall(inputTileCoordinate);
            VerifyMemoryCacheWrite(providedTile);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldNotCacheTileIfProvidedTileIsExpiredAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            DateTimeOffset currentDate = GetRandomDateTimeOffset();
            TileCoordinate inputTileCoordinate = CreateRandomTileCoordinate();
            Tile providedTile = CreateRandomTile(inputTileCoordinate, expiresDate: currentDate);
            Tile expectedTile = providedTile.DeepClone();
            SetupCurrentDate(currentDate);
            SetupMemoryCache(inputTileCoordinate, maybeTile: null);
            SetupStorage(inputTileCoordinate, maybeTile: null);
            SetupProvider(inputTileCoordinate, providedTile, isPersistentCachingAllowed: true);

            // when
            Tile actualTile =
                await this.tileOrchestrationService.RetrieveTileAsync(
                    inputTileCoordinate,
                    cancellationToken);

            // then
            actualTile.Should().BeEquivalentTo(expectedTile);
            VerifyMemoryCacheRead(inputTileCoordinate);
            VerifyStorageRead(inputTileCoordinate);
            VerifyProviderCall(inputTileCoordinate);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldNotUseStorageIfPersistentCachingIsNotAllowedAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            DateTimeOffset currentDate = GetRandomDateTimeOffset();
            TileCoordinate inputTileCoordinate = CreateRandomTileCoordinate();
            Tile providedTile = CreateRandomTile(inputTileCoordinate, expiresDate: currentDate.AddDays(1));
            Tile expectedTile = providedTile.DeepClone();
            SetupCurrentDate(currentDate);
            SetupMemoryCache(inputTileCoordinate, maybeTile: null);
            SetupProvider(inputTileCoordinate, providedTile, isPersistentCachingAllowed: false);

            // when
            Tile actualTile =
                await this.tileOrchestrationService.RetrieveTileAsync(
                    inputTileCoordinate,
                    cancellationToken);

            // then
            actualTile.Should().BeEquivalentTo(expectedTile);
            VerifyMemoryCacheRead(inputTileCoordinate);
            VerifyProviderCall(inputTileCoordinate);
            VerifyMemoryCacheWrite(providedTile);

            this.tileServiceMock.Verify(service =>
                service.RetrieveTileCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(StorageFailures))]
        public async Task ShouldRetrieveTileFromProviderIfStorageFailsAsync(Xeption storageException)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            DateTimeOffset currentDate = GetRandomDateTimeOffset();
            TileCoordinate inputTileCoordinate = CreateRandomTileCoordinate();
            Tile providedTile = CreateRandomTile(inputTileCoordinate, expiresDate: currentDate.AddDays(1));
            Tile expectedTile = providedTile.DeepClone();
            SetupCurrentDate(currentDate);
            SetupMemoryCache(inputTileCoordinate, maybeTile: null);
            SetupProvider(inputTileCoordinate, providedTile, isPersistentCachingAllowed: true);

            this.tileStorageServiceMock.Setup(service =>
                service.RetrieveTileByCoordinateAsync(inputTileCoordinate, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(storageException);

            this.tileStorageServiceMock.Setup(service =>
                service.AddTileAsync(providedTile, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(storageException);

            // when
            Tile actualTile =
                await this.tileOrchestrationService.RetrieveTileAsync(
                    inputTileCoordinate,
                    cancellationToken);

            // then
            actualTile.Should().BeEquivalentTo(expectedTile);
            VerifyMemoryCacheRead(inputTileCoordinate);
            VerifyStorageRead(inputTileCoordinate);
            VerifyProviderCall(inputTileCoordinate);
            VerifyMemoryCacheWrite(providedTile);
            VerifyStorageWrite(providedTile);
            VerifyNoOtherCalls();
        }
    }
}
