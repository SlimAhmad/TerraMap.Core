// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System.Threading.Tasks;
using FluentAssertions;
using Moq;

namespace TerraMap.Markers.Tests.Unit.Clients.Markers
{
    public partial class MarkerClientTests
    {
        [Fact]
        public async Task ShouldStopFollowingAsync()
        {
            // given
            bool isStoppedByUser = false;
            this.markerClient.FollowingStopped += (_, _) => isStoppedByUser = true;

            // when
            await this.markerClient.StopFollowingAsync(TestContext.Current.CancellationToken);

            // then
            isStoppedByUser.Should().BeFalse();

            this.markerOrchestrationServiceMock.Verify(service =>
                service.StopFollowingAsync(TestContext.Current.CancellationToken),
                    Times.Once);

            this.markerOrchestrationServiceMock.VerifyNoOtherCalls();
        }
    }
}
