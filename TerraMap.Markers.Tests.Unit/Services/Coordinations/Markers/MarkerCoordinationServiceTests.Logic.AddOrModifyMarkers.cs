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

namespace TerraMap.Markers.Tests.Unit.Services.Coordinations.Markers
{
    public partial class MarkerCoordinationServiceTests
    {
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ShouldAddOrModifyMarkersAndTheirRoutesAsync(bool expectedIsMoving)
        {
            // given
            var inputMarkers = new List<MarkerAnnotation>();
            MarkerFrame markerFrame = CreateMarkerFrame(expectedIsMoving);

            this.markerOrchestrationServiceMock.Setup(service =>
                service.AddOrModifyMarkersAsync(inputMarkers, TestContext.Current.CancellationToken))
                    .ReturnsAsync(markerFrame);

            // when
            bool actualIsMoving = await this.markerCoordinationService.AddOrModifyMarkersAsync(
                inputMarkers,
                TestContext.Current.CancellationToken);

            // then
            actualIsMoving.Should().Be(expectedIsMoving);

            this.markerOrchestrationServiceMock.Verify(service =>
                service.AddOrModifyMarkersAsync(inputMarkers, TestContext.Current.CancellationToken),
                    Times.Once);

            this.routeOrchestrationServiceMock.Verify(service =>
                service.ModifyRoutesAsync(
                    markerFrame.Markers,
                    markerFrame.MovementDuration,
                    TestContext.Current.CancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
