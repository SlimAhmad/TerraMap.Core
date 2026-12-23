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
        public async Task ShouldRetrieveAllOfflineRegionsAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            List<OfflineRegion> retrievedOfflineRegions =
                [CreateRandomOfflineRegion(), CreateRandomOfflineRegion()];

            List<OfflineRegion> expectedOfflineRegions = retrievedOfflineRegions.DeepClone();

            this.offlineRegionServiceMock.Setup(service =>
                service.RetrieveAllOfflineRegionsAsync(cancellationToken))
                    .ReturnsAsync(retrievedOfflineRegions);

            // when
            List<OfflineRegion> actualOfflineRegions =
                await this.offlineRegionOrchestrationService.RetrieveAllOfflineRegionsAsync(
                    cancellationToken);

            // then
            actualOfflineRegions.Should().BeEquivalentTo(expectedOfflineRegions);

            this.offlineRegionServiceMock.Verify(service =>
                service.RetrieveAllOfflineRegionsAsync(cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
