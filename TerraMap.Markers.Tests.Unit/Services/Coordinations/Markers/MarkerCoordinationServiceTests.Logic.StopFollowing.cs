// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System.Threading.Tasks;
using Moq;

namespace TerraMap.Markers.Tests.Unit.Services.Coordinations.Markers
{
    public partial class MarkerCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldStopFollowingAsync()
        {
            // given . when
            await this.markerCoordinationService.StopFollowingAsync(
                TestContext.Current.CancellationToken);

            // then
            this.markerOrchestrationServiceMock.Verify(service =>
                service.StopFollowingAsync(TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
