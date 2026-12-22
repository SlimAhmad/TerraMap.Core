// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using System.Threading;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Brokers.DateTimes;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Models.Services.Foundations.TileMemoryCaches.Exceptions;
using TerraMap.Core.Models.Services.Foundations.Tiles.Exceptions;
using TerraMap.Core.Models.Services.Foundations.TileStorages.Exceptions;
using TerraMap.Core.Services.Foundations.TileMemoryCaches;
using TerraMap.Core.Services.Foundations.Tiles;
using TerraMap.Core.Services.Foundations.TileStorages;
using TerraMap.Core.Services.Orchestrations.Tiles;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Orchestrations.Tiles
{
    public partial class TileOrchestrationServiceTests
    {
        private readonly Mock<ITileService> tileServiceMock;
        private readonly Mock<ITileMemoryCacheService> tileMemoryCacheServiceMock;
        private readonly Mock<ITileStorageService> tileStorageServiceMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ITileOrchestrationService tileOrchestrationService;

        public TileOrchestrationServiceTests()
        {
            this.tileServiceMock = new Mock<ITileService>();
            this.tileMemoryCacheServiceMock = new Mock<ITileMemoryCacheService>();
            this.tileStorageServiceMock = new Mock<ITileStorageService>();
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.tileOrchestrationService = new TileOrchestrationService(
                tileService: this.tileServiceMock.Object,
                tileMemoryCacheService: this.tileMemoryCacheServiceMock.Object,
                tileStorageService: this.tileStorageServiceMock.Object,
                dateTimeBroker: this.dateTimeBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> StorageFailures()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new TileStorageDependencyException(GetRandomString(), innerException),
                new TileStorageServiceException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new TileValidationException(GetRandomString(), innerException),
                new TileDependencyValidationException(GetRandomString(), innerException),
                new TileMemoryCacheValidationException(GetRandomString(), innerException),
                new TileStorageValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new TileDependencyException(GetRandomString(), innerException),
                new TileServiceException(GetRandomString(), innerException),
                new TileMemoryCacheDependencyException(GetRandomString(), innerException),
                new TileMemoryCacheServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: new DateTime()).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static TileCoordinate CreateRandomTileCoordinate() =>
            new Filler<TileCoordinate>().Create();

        private static Tile CreateRandomTile(TileCoordinate tileCoordinate, DateTimeOffset? expiresDate)
        {
            var filler = new Filler<Tile>();

            filler.Setup()
                .OnProperty(tile => tile.Coordinate).Use(tileCoordinate)
                .OnProperty(tile => tile.ExpiresDate).Use(expiresDate);

            return filler.Create();
        }

        private void SetupCurrentDate(DateTimeOffset currentDate)
        {
            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(currentDate);
        }

        private void SetupMemoryCache(TileCoordinate tileCoordinate, Tile maybeTile)
        {
            this.tileMemoryCacheServiceMock.Setup(service =>
                service.RetrieveTileByCoordinateAsync(tileCoordinate, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(maybeTile);

            this.tileMemoryCacheServiceMock.Setup(service =>
                service.AddTileAsync(It.IsAny<Tile>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync((Tile tile, CancellationToken _) => tile);
        }

        private void SetupStorage(TileCoordinate tileCoordinate, Tile maybeTile)
        {
            this.tileStorageServiceMock.Setup(service =>
                service.RetrieveTileByCoordinateAsync(tileCoordinate, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(maybeTile);
        }

        private void SetupProvider(TileCoordinate tileCoordinate, Tile tile, bool isPersistentCachingAllowed)
        {
            var tileCapabilities = new TileCapabilities();
            tileCapabilities.IsPersistentCachingAllowed = isPersistentCachingAllowed;

            this.tileServiceMock.Setup(service =>
                service.RetrieveTileCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(tileCapabilities);

            this.tileServiceMock.Setup(service =>
                service.RetrieveTileAsync(tileCoordinate, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(tile);
        }

        private void VerifyMemoryCacheRead(TileCoordinate tileCoordinate)
        {
            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.tileMemoryCacheServiceMock.Verify(service =>
                service.RetrieveTileByCoordinateAsync(tileCoordinate, It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        private void VerifyMemoryCacheWrite(Tile tile)
        {
            this.tileMemoryCacheServiceMock.Verify(service =>
                service.AddTileAsync(tile, It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        private void VerifyStorageRead(TileCoordinate tileCoordinate)
        {
            this.tileServiceMock.Verify(service =>
                service.RetrieveTileCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.tileStorageServiceMock.Verify(service =>
                service.RetrieveTileByCoordinateAsync(tileCoordinate, It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        private void VerifyStorageWrite(Tile tile)
        {
            this.tileStorageServiceMock.Verify(service =>
                service.AddTileAsync(tile, It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        private void VerifyProviderCall(TileCoordinate tileCoordinate)
        {
            this.tileServiceMock.Verify(service =>
                service.RetrieveTileAsync(tileCoordinate, It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        private void VerifyNoOtherCalls()
        {
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.tileMemoryCacheServiceMock.VerifyNoOtherCalls();
            this.tileStorageServiceMock.VerifyNoOtherCalls();
            this.tileServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
