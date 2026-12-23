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

namespace TerraMap.Core.Tests.Unit.Services.Orchestrations.OfflineRegions
{
    public partial class OfflineRegionOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRemoveOfflineRegionByIdAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            OfflineRegion storedOfflineRegion = CreateRandomOfflineRegion();
            OfflineRegion otherOfflineRegion = CreateRandomOfflineRegion();
            storedOfflineRegion.MaximumZoom = storedOfflineRegion.MinimumZoom;
            otherOfflineRegion.MaximumZoom = otherOfflineRegion.MinimumZoom;
            TileCoordinate ownCoordinate = CreateTileCoordinate(x: 1);

            this.offlineRegionServiceMock.Setup(service =>
                service.RetrieveAllOfflineRegionsAsync(cancellationToken))
                    .ReturnsAsync([otherOfflineRegion, storedOfflineRegion]);

            this.geometryBrokerMock.Setup(broker =>
                broker.GetTileCoordinatesAsync(storedOfflineRegion.Bounds, storedOfflineRegion.MinimumZoom))
                    .ReturnsAsync([ownCoordinate, CreateTileCoordinate(x: 2)]);

            this.geometryBrokerMock.Setup(broker =>
                broker.GetTileCoordinatesAsync(otherOfflineRegion.Bounds, otherOfflineRegion.MinimumZoom))
                    .ReturnsAsync([CreateTileCoordinate(x: 2), CreateTileCoordinate(x: 3)]);

            this.offlineRegionServiceMock.Setup(service =>
                service.RemoveOfflineRegionAsync(storedOfflineRegion, cancellationToken))
                    .ReturnsAsync(storedOfflineRegion);

            // when
            OfflineRegion actualOfflineRegion =
                await this.offlineRegionOrchestrationService.RemoveOfflineRegionByIdAsync(
                    storedOfflineRegion.Id,
                    cancellationToken);

            // then
            actualOfflineRegion.Should().BeSameAs(storedOfflineRegion);

            this.offlineRegionServiceMock.Verify(service =>
                service.RetrieveAllOfflineRegionsAsync(cancellationToken),
                    Times.Once);

            this.geometryBrokerMock.Verify(broker =>
                broker.GetTileCoordinatesAsync(It.IsAny<CoordinateBounds>(), It.IsAny<int>()),
                    Times.Exactly(2));

            this.tileStorageServiceMock.Verify(service =>
                service.RemoveTileByCoordinateAsync(ownCoordinate, cancellationToken),
                    Times.Once);

            this.offlineRegionServiceMock.Verify(service =>
                service.RemoveOfflineRegionAsync(storedOfflineRegion, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
