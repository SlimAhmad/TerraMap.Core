// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements;

namespace TerraMap.Markers.Tests.Unit.Services.Orchestrations.Markers
{
    public partial class MarkerOrchestrationServiceTests
    {
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ShouldRefreshMarkersAsync(bool isMoving)
        {
            // given
            MarkerFrame currentMarkerFrame = CreateRandomMarkerFrame(isMoving);
            SetupCurrentMarkerFrame(currentMarkerFrame);

            // when
            MarkerFrame actualMarkerFrame = await this.markerOrchestrationService.RefreshMarkersAsync(
                TestContext.Current.CancellationToken);

            // then
            actualMarkerFrame.Should().BeSameAs(currentMarkerFrame);
            VerifyCurrentMarkersAreShown(currentMarkerFrame);
            VerifyNoOtherCalls();
        }
    }
}
