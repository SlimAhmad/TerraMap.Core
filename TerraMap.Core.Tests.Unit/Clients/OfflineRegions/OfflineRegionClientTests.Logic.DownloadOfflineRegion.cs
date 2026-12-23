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
        public async Task ShouldDownloadOfflineRegionAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            OfflineRegion inputOfflineRegion = new Filler<OfflineRegion>().WithDates().Create();
            IProgress<OfflineRegion> inputProgress = new Progress<OfflineRegion>();
            OfflineRegion returnedValue = new Filler<OfflineRegion>().WithDates().Create();
            OfflineRegion expectedValue = returnedValue.DeepClone();

            this.offlineRegionOrchestrationServiceMock.Setup(service =>
                service.DownloadOfflineRegionAsync(inputOfflineRegion, inputProgress, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            OfflineRegion actualValue =
                await this.offlineRegionClient.DownloadOfflineRegionAsync(
                    inputOfflineRegion,
                    inputProgress,
                    cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.offlineRegionOrchestrationServiceMock.Verify(service =>
                service.DownloadOfflineRegionAsync(inputOfflineRegion, inputProgress, cancellationToken),
                    Times.Once);

            this.offlineRegionOrchestrationServiceMock.VerifyNoOtherCalls();
        }
    }
}
