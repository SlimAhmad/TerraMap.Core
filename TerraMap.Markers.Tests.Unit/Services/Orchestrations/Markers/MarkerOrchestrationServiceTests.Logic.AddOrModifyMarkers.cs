// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements;

namespace TerraMap.Markers.Tests.Unit.Services.Orchestrations.Markers
{
    public partial class MarkerOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldLetAnimatedMapMoveMarkersAsync()
        {
            // given
            List<MarkerAnnotation> inputMarkers = [CreateRandomMarker()];
            MarkerFrame markerFrame = CreateRandomMarkerFrame(isMoving: true);
            SetupIsAnimated(isAnimated: true);

            this.markerMovementServiceMock.Setup(service =>
                service.AddOrModifyMarkersAsync(inputMarkers, TestContext.Current.CancellationToken))
                    .ReturnsAsync(markerFrame);

            // when
            bool actualIsMoving = await this.markerOrchestrationService.AddOrModifyMarkersAsync(
                inputMarkers,
                TestContext.Current.CancellationToken);

            // then
            actualIsMoving.Should().BeFalse();
            VerifyIsAnimatedRead();

            this.markerMovementServiceMock.Verify(service =>
                service.AddOrModifyMarkersAsync(inputMarkers, TestContext.Current.CancellationToken),
                    Times.Once);

            this.markerLayerServiceMock.Verify(service =>
                service.ModifyMarkersAsync(
                    markerFrame.Markers,
                    markerFrame.MovementDuration,
                    TestContext.Current.CancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ShouldShowCurrentMarkersIfMapIsNotAnimatedAsync(bool expectedIsMoving)
        {
            // given
            List<MarkerAnnotation> inputMarkers = [CreateRandomMarker()];
            MarkerFrame markerFrame = CreateRandomMarkerFrame(expectedIsMoving);
            MarkerFrame currentMarkerFrame = CreateRandomMarkerFrame(expectedIsMoving);
            SetupIsAnimated(isAnimated: false);
            SetupCurrentMarkerFrame(currentMarkerFrame);

            this.markerMovementServiceMock.Setup(service =>
                service.AddOrModifyMarkersAsync(inputMarkers, TestContext.Current.CancellationToken))
                    .ReturnsAsync(markerFrame);

            // when
            bool actualIsMoving = await this.markerOrchestrationService.AddOrModifyMarkersAsync(
                inputMarkers,
                TestContext.Current.CancellationToken);

            // then
            actualIsMoving.Should().Be(expectedIsMoving);
            VerifyIsAnimatedRead();
            VerifyCurrentMarkersAreShown(currentMarkerFrame);

            this.markerMovementServiceMock.Verify(service =>
                service.AddOrModifyMarkersAsync(inputMarkers, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
