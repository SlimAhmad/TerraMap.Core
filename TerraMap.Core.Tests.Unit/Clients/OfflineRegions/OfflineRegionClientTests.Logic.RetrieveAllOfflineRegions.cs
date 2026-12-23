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
        public async Task ShouldRetrieveAllOfflineRegionsAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            List<OfflineRegion> returnedValue = new Filler<OfflineRegion>().WithDates().Create(count: 3).ToList();
            List<OfflineRegion> expectedValue = returnedValue.DeepClone();

            this.offlineRegionOrchestrationServiceMock.Setup(service =>
                service.RetrieveAllOfflineRegionsAsync(cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            List<OfflineRegion> actualValue =
                await this.offlineRegionClient.RetrieveAllOfflineRegionsAsync(cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.offlineRegionOrchestrationServiceMock.Verify(service =>
                service.RetrieveAllOfflineRegionsAsync(cancellationToken),
                    Times.Once);

            this.offlineRegionOrchestrationServiceMock.VerifyNoOtherCalls();
        }
    }
}
