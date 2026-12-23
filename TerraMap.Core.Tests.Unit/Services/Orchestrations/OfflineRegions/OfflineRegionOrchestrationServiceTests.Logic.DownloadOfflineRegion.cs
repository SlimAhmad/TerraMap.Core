// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.OfflineRegions;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Foundations.Tiles.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Orchestrations.OfflineRegions
{
    public partial class OfflineRegionOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldDownloadOfflineRegionAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            DateTimeOffset currentDate = DateTimeOffset.UtcNow;
            OfflineRegion inputOfflineRegion = CreateRandomOfflineRegion();
            var progressMock = new Mock<IProgress<OfflineRegion>>();
            TileCoordinate storedCoordinate = CreateTileCoordinate(x: 1);
            TileCoordinate expiredCoordinate = CreateTileCoordinate(x: 2);
            TileCoordinate newCoordinate = CreateTileCoordinate(x: 3);
            TileCoordinate emptyCoordinate = CreateTileCoordinate(x: 4);
            var storedTile = new Tile { Coordinate = storedCoordinate, ExpiresDate = currentDate.AddDays(1) };
            var expiredTile = new Tile { Coordinate = expiredCoordinate, ExpiresDate = currentDate };
            var providedTile = new Tile();
            Tile noTile = null;

            var tileValidationException =
                new TileValidationException(
                    message: GetRandomString(),
                    innerException: new NotFoundTileException(message: GetRandomString()));

            OfflineRegion startedOfflineRegion = inputOfflineRegion.DeepClone();
            startedOfflineRegion.TileCount = 4;
            startedOfflineRegion.DownloadedTileCount = 0;
            startedOfflineRegion.CreatedDate = currentDate;
            startedOfflineRegion.UpdatedDate = currentDate;
            OfflineRegion expectedOfflineRegion = startedOfflineRegion.DeepClone();
            expectedOfflineRegion.DownloadedTileCount = 4;

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(currentDate);

            this.tileServiceMock.Setup(service =>
                service.RetrieveTileCapabilitiesAsync(cancellationToken))
                    .ReturnsAsync(CreateTileCapabilities());

            this.geometryBrokerMock.Setup(broker =>
                broker.GetTileCoordinatesAsync(inputOfflineRegion.Bounds, inputOfflineRegion.MinimumZoom))
                    .ReturnsAsync([storedCoordinate]);

            this.geometryBrokerMock.Setup(broker =>
                broker.GetTileCoordinatesAsync(inputOfflineRegion.Bounds, inputOfflineRegion.MaximumZoom))
                    .ReturnsAsync([expiredCoordinate, newCoordinate, emptyCoordinate]);

            this.tileStorageServiceMock.Setup(service =>
                service.RetrieveTileByCoordinateAsync(It.IsAny<TileCoordinate>(), cancellationToken))
                    .ReturnsAsync(noTile);

            this.tileStorageServiceMock.Setup(service =>
                service.RetrieveTileByCoordinateAsync(storedCoordinate, cancellationToken))
                    .ReturnsAsync(storedTile);

            this.tileStorageServiceMock.Setup(service =>
                service.RetrieveTileByCoordinateAsync(expiredCoordinate, cancellationToken))
                    .ReturnsAsync(expiredTile);

            this.tileServiceMock.Setup(service =>
                service.RetrieveTileAsync(It.IsAny<TileCoordinate>(), cancellationToken))
                    .ReturnsAsync(providedTile);

            this.tileServiceMock.Setup(service =>
                service.RetrieveTileAsync(emptyCoordinate, cancellationToken))
                    .ThrowsAsync(tileValidationException);

            // when
            OfflineRegion actualOfflineRegion =
                await this.offlineRegionOrchestrationService.DownloadOfflineRegionAsync(
                    inputOfflineRegion,
                    progressMock.Object,
                    cancellationToken);

            // then
            actualOfflineRegion.Should().BeEquivalentTo(expectedOfflineRegion);

            this.offlineRegionServiceMock.Verify(service =>
                service.AddOfflineRegionAsync(
                    It.Is(SameOfflineRegionAs(startedOfflineRegion)),
                    cancellationToken),
                        Times.Once);

            this.offlineRegionServiceMock.Verify(service =>
                service.AddOfflineRegionAsync(
                    It.Is(SameOfflineRegionAs(expectedOfflineRegion)),
                    cancellationToken),
                        Times.Once);

            progressMock.Verify(progress =>
                progress.Report(It.Is(SameOfflineRegionAs(expectedOfflineRegion))),
                    Times.Once);

            this.tileServiceMock.Verify(service =>
                service.RetrieveTileAsync(storedCoordinate, cancellationToken),
                    Times.Never);

            this.tileServiceMock.Verify(service =>
                service.RetrieveTileAsync(It.IsAny<TileCoordinate>(), cancellationToken),
                    Times.Exactly(3));

            this.tileStorageServiceMock.Verify(service =>
                service.AddTileAsync(providedTile, cancellationToken),
                    Times.Exactly(2));

            this.offlineRegionServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldSaveProgressWhileDownloadingOfflineRegionAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            OfflineRegion inputOfflineRegion = CreateRandomOfflineRegion();
            inputOfflineRegion.MaximumZoom = inputOfflineRegion.MinimumZoom;
            var savedTileCounts = new List<int>();

            this.tileServiceMock.Setup(service =>
                service.RetrieveTileCapabilitiesAsync(cancellationToken))
                    .ReturnsAsync(CreateTileCapabilities());

            this.geometryBrokerMock.Setup(broker =>
                broker.GetTileCoordinatesAsync(inputOfflineRegion.Bounds, inputOfflineRegion.MinimumZoom))
                    .ReturnsAsync(Enumerable.Range(start: 0, count: 150).Select(CreateTileCoordinate));

            this.offlineRegionServiceMock.Setup(service =>
                service.AddOfflineRegionAsync(It.IsAny<OfflineRegion>(), cancellationToken))
                    .Callback((OfflineRegion offlineRegion, CancellationToken _) =>
                        savedTileCounts.Add(offlineRegion.DownloadedTileCount));

            // when
            await this.offlineRegionOrchestrationService.DownloadOfflineRegionAsync(
                inputOfflineRegion,
                progress: null,
                cancellationToken);

            // then
            savedTileCounts.Should().Equal(0, 100, 150);
        }
    }
}
