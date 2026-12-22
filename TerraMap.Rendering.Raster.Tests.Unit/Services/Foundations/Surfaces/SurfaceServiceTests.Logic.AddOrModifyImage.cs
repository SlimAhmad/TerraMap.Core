// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using SkiaSharp;
using TerraMap.Abstractions.Annotations;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Surfaces
{
    public partial class SurfaceServiceTests
    {
        [Fact]
        public async Task ShouldAddOrModifyImageAsync()
        {
            // given
            MapImage inputMapImage = CreateRandomMapImage();
            using SKImage decodedImage = CreateImage();

            this.surfaceBrokerMock.Setup(broker =>
                broker.DecodeImageAsync(inputMapImage.Content))
                    .ReturnsAsync(decodedImage);

            // when
            await this.surfaceService.AddOrModifyImageAsync(inputMapImage, TestContext.Current.CancellationToken);

            // then
            VerifyDecode(inputMapImage.Content);

            this.surfaceBrokerMock.Verify(broker =>
                broker.UpsertSurfaceImageAsync(It.Is<SurfaceImage>(surfaceImage =>
                    surfaceImage.Id == inputMapImage.Id
                        && surfaceImage.Image == decodedImage
                        && surfaceImage.PixelRatio == inputMapImage.PixelRatio)),
                            Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
