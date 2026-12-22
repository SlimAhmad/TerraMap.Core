// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Skia.Models.Renderers;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldModifyCameraByZoomAsync()
        {
            // given
            var inputScreenPoint = new ScreenPoint(X: 1, Y: 2);
            double inputZoomDelta = 3;
            var expectedMapCamera = new MapCamera();

            this.sceneServiceMock.Setup(service =>
                service.ModifyCameraByZoomAsync(
                    inputScreenPoint,
                    inputZoomDelta,
                    TestContext.Current.CancellationToken))
                    .ReturnsAsync(expectedMapCamera);

            // when
            MapCamera actualMapCamera = await this.mapOrchestrationService.ModifyCameraByZoomAsync(
                inputScreenPoint,
                inputZoomDelta,
                TestContext.Current.CancellationToken);

            // then
            actualMapCamera.Should().BeSameAs(expectedMapCamera);

            this.sceneServiceMock.Verify(service =>
                service.ModifyCameraByZoomAsync(
                    inputScreenPoint,
                    inputZoomDelta,
                    TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
