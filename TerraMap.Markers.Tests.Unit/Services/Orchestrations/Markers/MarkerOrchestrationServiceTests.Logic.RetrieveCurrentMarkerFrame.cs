// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements;

namespace TerraMap.Markers.Tests.Unit.Services.Orchestrations.Markers
{
    public partial class MarkerOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveCurrentMarkerFrameAsync()
        {
            // given
            MarkerFrame expectedMarkerFrame = CreateRandomMarkerFrame(isMoving: true);
            SetupCurrentMarkerFrame(expectedMarkerFrame);

            // when
            MarkerFrame actualMarkerFrame = await this.markerOrchestrationService.RetrieveCurrentMarkerFrameAsync(
                TestContext.Current.CancellationToken);

            // then
            actualMarkerFrame.Should().BeSameAs(expectedMarkerFrame);

            this.markerMovementServiceMock.Verify(service =>
                service.RetrieveCurrentMarkerFrameAsync(TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
