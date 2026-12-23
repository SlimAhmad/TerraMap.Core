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
using TerraMap.Abstractions.OfflineRegions;
using Tynamix.ObjectFiller;

namespace TerraMap.Core.Tests.Unit.Clients.OfflineRegions
{
    public partial class OfflineRegionClientTests
    {
        [Fact]
        public async Task ShouldRemoveOfflineRegionByIdAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Guid inputOfflineRegionId = Guid.NewGuid();
            OfflineRegion returnedValue = new Filler<OfflineRegion>().WithDates().Create();
            OfflineRegion expectedValue = returnedValue.DeepClone();

            this.offlineRegionOrchestrationServiceMock.Setup(service =>
                service.RemoveOfflineRegionByIdAsync(inputOfflineRegionId, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            OfflineRegion actualValue =
                await this.offlineRegionClient.RemoveOfflineRegionByIdAsync(inputOfflineRegionId, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.offlineRegionOrchestrationServiceMock.Verify(service =>
                service.RemoveOfflineRegionByIdAsync(inputOfflineRegionId, cancellationToken),
                    Times.Once);

            this.offlineRegionOrchestrationServiceMock.VerifyNoOtherCalls();
        }
    }
}
