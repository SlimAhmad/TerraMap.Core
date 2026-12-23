// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements;

namespace TerraMap.Markers.Tests.Unit.Services.Orchestrations.Markers
{
    public partial class MarkerOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRemoveMarkerByIdFromAnimatedMapAsync()
        {
            // given
            string inputId = GetRandomString();
            SetupIsAnimated(isAnimated: true);

            // when
            await this.markerOrchestrationService.RemoveMarkerByIdAsync(
                inputId,
                TestContext.Current.CancellationToken);

            // then
            VerifyIsAnimatedRead();

            this.markerMovementServiceMock.Verify(service =>
                service.RemoveMarkerByIdAsync(inputId, TestContext.Current.CancellationToken),
                    Times.Once);

            this.markerLayerServiceMock.Verify(service =>
                service.RemoveMarkerByIdAsync(inputId, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRemoveMarkerByIdAndShowTheOthersAsync()
        {
            // given
            string inputId = GetRandomString();
            MarkerFrame currentMarkerFrame = CreateRandomMarkerFrame(isMoving: false);
            SetupIsAnimated(isAnimated: false);
            SetupCurrentMarkerFrame(currentMarkerFrame);

            // when
            await this.markerOrchestrationService.RemoveMarkerByIdAsync(
                inputId,
                TestContext.Current.CancellationToken);

            // then
            VerifyIsAnimatedRead();
            VerifyCurrentMarkersAreShown(currentMarkerFrame);

            this.markerMovementServiceMock.Verify(service =>
                service.RemoveMarkerByIdAsync(inputId, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
