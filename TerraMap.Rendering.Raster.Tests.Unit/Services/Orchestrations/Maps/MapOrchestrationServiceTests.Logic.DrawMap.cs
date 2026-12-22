// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using SkiaSharp;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldDrawMapAsync()
        {
            // given
            using var inputCanvas = new SKCanvas(new SKBitmap(width: 1, height: 1));
            var scene = new Scene();

            this.sceneServiceMock.Setup(service =>
                service.RetrieveSceneAsync(TestContext.Current.CancellationToken))
                    .ReturnsAsync(scene);

            // when
            await this.mapOrchestrationService.DrawMapAsync(inputCanvas, TestContext.Current.CancellationToken);

            // then
            this.sceneServiceMock.Verify(service =>
                service.RetrieveSceneAsync(TestContext.Current.CancellationToken),
                    Times.Once);

            this.surfaceServiceMock.Verify(service =>
                service.DrawSceneAsync(inputCanvas, scene, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
