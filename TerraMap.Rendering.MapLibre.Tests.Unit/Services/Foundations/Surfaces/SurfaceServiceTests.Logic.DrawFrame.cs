// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using SkiaSharp;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Surfaces
{
    public partial class SurfaceServiceTests
    {
        [Fact]
        public async Task ShouldDrawFrameAsync()
        {
            // given
            using SKCanvas inputCanvas = CreateCanvas();

            // when
            await this.surfaceService.DrawFrameAsync(inputCanvas, TestContext.Current.CancellationToken);

            // then
            this.surfaceBrokerMock.Verify(broker =>
                broker.DrawFrameAsync(inputCanvas),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
