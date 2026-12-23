// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.OfflineRegions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.OfflineRegions
{
    public partial class OfflineRegionServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveAllOfflineRegionsAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            List<OfflineRegion> returnedValue = [CreateRandomOfflineRegion(), CreateRandomOfflineRegion()];
            List<OfflineRegion> expectedValue = returnedValue.DeepClone();

            this.offlineRegionStorageBrokerMock.Setup(broker =>
                broker.SelectAllOfflineRegionsAsync(cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            List<OfflineRegion> actualValue =
                await this.offlineRegionService.RetrieveAllOfflineRegionsAsync(
                    cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.offlineRegionStorageBrokerMock.Verify(broker =>
                broker.SelectAllOfflineRegionsAsync(cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
