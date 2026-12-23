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
            MarkerFrame actualMarkerFrame = await this.markerOrchestrationService.AddOrModifyMarkersAsync(
                inputMarkers,
                TestContext.Current.CancellationToken);

            // then
            actualMarkerFrame.Should().BeSameAs(markerFrame);
            actualMarkerFrame.IsMoving.Should().BeFalse();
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
        public async Task ShouldShowCurrentMarkersIfMapIsNotAnimatedAsync(bool isMoving)
        {
            // given
            List<MarkerAnnotation> inputMarkers = [CreateRandomMarker()];
            MarkerFrame markerFrame = CreateRandomMarkerFrame(isMoving);
            MarkerFrame currentMarkerFrame = CreateRandomMarkerFrame(isMoving);
            SetupIsAnimated(isAnimated: false);
            SetupCurrentMarkerFrame(currentMarkerFrame);

            this.markerMovementServiceMock.Setup(service =>
                service.AddOrModifyMarkersAsync(inputMarkers, TestContext.Current.CancellationToken))
                    .ReturnsAsync(markerFrame);

            // when
            MarkerFrame actualMarkerFrame = await this.markerOrchestrationService.AddOrModifyMarkersAsync(
                inputMarkers,
                TestContext.Current.CancellationToken);

            // then
            actualMarkerFrame.Should().BeSameAs(currentMarkerFrame);
            VerifyIsAnimatedRead();
            VerifyCurrentMarkersAreShown(currentMarkerFrame);

            this.markerMovementServiceMock.Verify(service =>
                service.AddOrModifyMarkersAsync(inputMarkers, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
