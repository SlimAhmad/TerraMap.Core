// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Surfaces
{
    public partial class SurfaceServiceTests
    {
        [Fact]
        public async Task ShouldModifyTileImageAsFailedAsync()
        {
            // given
            TileImage inputTileImage =
                CreateTileImage(new TileImageKey(GetRandomString(), Zoom: 1, X: 0, Y: 0));

            // when
            await this.surfaceService.ModifyTileImageAsFailedAsync(
                inputTileImage,
                TestContext.Current.CancellationToken);

            // then
            VerifyDateRead();

            this.surfaceBrokerMock.Verify(broker =>
                broker.UpdateTileImageAsync(
                    It.Is<TileImage>(tileImage =>
                        tileImage.Key == inputTileImage.Key
                            && tileImage.Status == TileImageStatus.Failed
                            && tileImage.Image == null
                            && tileImage.UsedDate == currentDate),
                    inputTileImage),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
