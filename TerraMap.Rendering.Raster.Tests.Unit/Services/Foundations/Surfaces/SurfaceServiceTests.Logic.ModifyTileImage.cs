// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using SkiaSharp;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Surfaces
{
    public partial class SurfaceServiceTests
    {
        [Fact]
        public async Task ShouldModifyTileImageAsync()
        {
            // given
            TileImage inputTileImage =
                CreateTileImage(new TileImageKey(GetRandomString(), Zoom: 1, X: 0, Y: 0));

            var inputTile = new Tile();
            inputTile.Content = CreateRandomContent();
            using SKImage decodedImage = CreateImage();

            this.surfaceBrokerMock.Setup(broker =>
                broker.DecodeImageAsync(inputTile.Content))
                    .ReturnsAsync(decodedImage);

            // when
            await this.surfaceService.ModifyTileImageAsync(
                inputTileImage,
                inputTile,
                TestContext.Current.CancellationToken);

            // then
            VerifyDecode(inputTile.Content);
            VerifyDateRead();

            this.surfaceBrokerMock.Verify(broker =>
                broker.UpdateTileImageAsync(
                    It.Is<TileImage>(tileImage =>
                        tileImage.Key == inputTileImage.Key
                            && tileImage.Status == TileImageStatus.Loaded
                            && tileImage.Image == decodedImage
                            && tileImage.UsedDate == currentDate),
                    inputTileImage),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
