// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using KellermanSoftware.CompareNetObjects;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.OfflineRegions;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Brokers.DateTimes;
using TerraMap.Core.Brokers.Geometries;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Models.Services.Foundations.OfflineRegions.Exceptions;
using TerraMap.Core.Models.Services.Foundations.Tiles.Exceptions;
using TerraMap.Core.Models.Services.Foundations.TileStorages.Exceptions;
using TerraMap.Core.Services.Foundations.OfflineRegions;
using TerraMap.Core.Services.Foundations.Tiles;
using TerraMap.Core.Services.Foundations.TileStorages;
using TerraMap.Core.Services.Orchestrations.OfflineRegions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Orchestrations.OfflineRegions
{
    public partial class OfflineRegionOrchestrationServiceTests
    {
        private readonly Mock<IOfflineRegionService> offlineRegionServiceMock;
        private readonly Mock<ITileService> tileServiceMock;
        private readonly Mock<ITileStorageService> tileStorageServiceMock;
        private readonly Mock<IGeometryBroker> geometryBrokerMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IOfflineRegionOrchestrationService offlineRegionOrchestrationService;

        public OfflineRegionOrchestrationServiceTests()
        {
            this.offlineRegionServiceMock = new Mock<IOfflineRegionService>();
            this.tileServiceMock = new Mock<ITileService>();
            this.tileStorageServiceMock = new Mock<ITileStorageService>();
            this.geometryBrokerMock = new Mock<IGeometryBroker>();
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.offlineRegionOrchestrationService = new OfflineRegionOrchestrationService(
                offlineRegionService: this.offlineRegionServiceMock.Object,
                tileService: this.tileServiceMock.Object,
                tileStorageService: this.tileStorageServiceMock.Object,
                geometryBroker: this.geometryBrokerMock.Object,
                dateTimeBroker: this.dateTimeBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new OfflineRegionValidationException(GetRandomString(), innerException),
                new TileValidationException(GetRandomString(), innerException),
                new TileDependencyValidationException(GetRandomString(), innerException),
                new TileStorageValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new OfflineRegionDependencyException(GetRandomString(), innerException),
                new OfflineRegionServiceException(GetRandomString(), innerException),
                new TileDependencyException(GetRandomString(), innerException),
                new TileServiceException(GetRandomString(), innerException),
                new TileStorageDependencyException(GetRandomString(), innerException),
                new TileStorageServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static int GetRandomNumber() =>
            new IntRange(min: 2, max: 10).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static Expression<Func<OfflineRegion, bool>> SameOfflineRegionAs(
            OfflineRegion expectedOfflineRegion)
        {
            return actualOfflineRegion =>
                new CompareLogic().Compare(expectedOfflineRegion, actualOfflineRegion).AreEqual;
        }

        private static TileCoordinate CreateTileCoordinate(int x) =>
            new TileCoordinate { Zoom = 9, X = x, Y = 5 };

        private static TileCapabilities CreateTileCapabilities() =>
            new TileCapabilities { IsPersistentCachingAllowed = true, IsOfflineDownloadAllowed = true };

        private static OfflineRegion CreateRandomOfflineRegion()
        {
            return new OfflineRegion
            {
                Id = Guid.NewGuid(),
                Name = GetRandomString(),
                Bounds = new CoordinateBounds { South = 6.4, West = 3.3, North = 6.6, East = 3.5 },
                MinimumZoom = 8,
                MaximumZoom = 9
            };
        }

        private void VerifyNoOtherCalls()
        {
            this.offlineRegionServiceMock.VerifyNoOtherCalls();
            this.tileServiceMock.VerifyNoOtherCalls();
            this.tileStorageServiceMock.VerifyNoOtherCalls();
            this.geometryBrokerMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
