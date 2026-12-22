// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using SkiaSharp;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldDrawMapAsync()
        {
            // given
            var inputCanvas = new SKCanvas(new SKBitmap(width: 1, height: 1));

            // when
            await this.mapOrchestrationService.DrawMapAsync(
                inputCanvas,
                TestContext.Current.CancellationToken);

            // then
            this.surfaceServiceMock.Verify(service =>
                service.DrawFrameAsync(inputCanvas, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
