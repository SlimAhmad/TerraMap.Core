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
        public async Task ShouldAddOfflineRegionAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            OfflineRegion inputOfflineRegion = CreateRandomOfflineRegion();
            OfflineRegion returnedValue = CreateRandomOfflineRegion();
            OfflineRegion expectedValue = returnedValue.DeepClone();

            this.offlineRegionStorageBrokerMock.Setup(broker =>
                broker.InsertOrReplaceOfflineRegionAsync(inputOfflineRegion, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            OfflineRegion actualValue =
                await this.offlineRegionService.AddOfflineRegionAsync(
                    inputOfflineRegion,
                    cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.offlineRegionStorageBrokerMock.Verify(broker =>
                broker.InsertOrReplaceOfflineRegionAsync(inputOfflineRegion, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
