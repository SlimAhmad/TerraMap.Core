// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System.Threading.Tasks;
using Moq;

namespace TerraMap.Markers.Tests.Unit.Services.Orchestrations.Markers
{
    public partial class MarkerOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldStopFollowingAsync()
        {
            // when
            await this.markerOrchestrationService.StopFollowingAsync(TestContext.Current.CancellationToken);

            // then
            this.markerCameraServiceMock.Verify(service =>
                service.StopFollowingAsync(TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
