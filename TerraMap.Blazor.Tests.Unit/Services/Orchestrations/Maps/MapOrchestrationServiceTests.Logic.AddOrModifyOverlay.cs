// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using TerraMap.Blazor.Models.Renderers;

namespace TerraMap.Blazor.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldAddOrModifyOverlayAsync()
        {
            // given
            WebMapOverlay inputWebMapOverlay = CreateRandomWebMapOverlay();

            // when
            await this.mapOrchestrationService.AddOrModifyOverlayAsync(
                inputWebMapOverlay,
                TestContext.Current.CancellationToken);

            // then
            this.sceneServiceMock.Verify(service =>
                service.AddOrModifyOverlayAsync(inputWebMapOverlay, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
