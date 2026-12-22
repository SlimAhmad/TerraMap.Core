// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Surfaces
{
    public partial class SurfaceServiceTests
    {
        [Fact]
        public async Task ShouldAddFirstMissingTileImageAsync()
        {
            // given
            Scene inputScene = CreateRasterScene();
            VisibleTile loadedTile = CreateVisibleTile(zoom: 3, x: 1, y: 2);
            VisibleTile missingTile = CreateVisibleTile(zoom: 3, x: 2, y: 2);
            TileImageKey expectedKey = CreateKey(inputScene, missingTile);
            SetupVisibleTiles(inputScene, loadedTile, missingTile);
            SetupTileImage(CreateTileImage(CreateKey(inputScene, loadedTile), TileImageStatus.Loaded));

            this.surfaceBrokerMock.Setup(broker =>
                broker.InsertTileImageAsync(It.IsAny<TileImage>()))
                    .ReturnsAsync(true);

            // when
            TileImage actualTileImage = await this.surfaceService.AddNextTileImageAsync(
                inputScene,
                TestContext.Current.CancellationToken);

            // then
            actualTileImage.Key.Should().Be(expectedKey);
            actualTileImage.Status.Should().Be(TileImageStatus.Requested);
            actualTileImage.UsedDate.Should().Be(currentDate);

            this.surfaceBrokerMock.Verify(broker =>
                broker.InsertTileImageAsync(actualTileImage),
                    Times.Once);
        }

        [Fact]
        public async Task ShouldAddNoTileImageIfAnotherRequestAddedItFirstAsync()
        {
            // given
            Scene inputScene = CreateRasterScene();
            SetupVisibleTiles(inputScene, CreateVisibleTile(zoom: 3, x: 1, y: 2));

            this.surfaceBrokerMock.Setup(broker =>
                broker.InsertTileImageAsync(It.IsAny<TileImage>()))
                    .ReturnsAsync(false);

            // when
            TileImage actualTileImage = await this.surfaceService.AddNextTileImageAsync(
                inputScene,
                TestContext.Current.CancellationToken);

            // then
            actualTileImage.Should().BeNull();
        }

        [Theory]
        [InlineData(29, false)]
        [InlineData(30, true)]
        public async Task ShouldRetryFailedTileImageOnlyAfterDelayAsync(int secondsSinceFailure, bool expectedIsRetried)
        {
            // given
            Scene inputScene = CreateRasterScene();
            VisibleTile failedTile = CreateVisibleTile(zoom: 3, x: 1, y: 2);
            TileImage failedTileImage = CreateTileImage(CreateKey(inputScene, failedTile), TileImageStatus.Failed);
            failedTileImage.UsedDate = currentDate.AddSeconds(-secondsSinceFailure);
            TimeSpan retryDelay = TimeSpan.FromSeconds(30);
            SetupVisibleTiles(inputScene, failedTile);
            SetupTileImage(failedTileImage);

            this.surfaceBrokerMock.Setup(broker =>
                broker.GetTileRetryDelayAsync())
                    .ReturnsAsync(retryDelay);

            this.surfaceBrokerMock.Setup(broker =>
                broker.UpdateTileImageAsync(It.IsAny<TileImage>(), failedTileImage))
                    .ReturnsAsync(true);

            // when
            TileImage actualTileImage = await this.surfaceService.AddNextTileImageAsync(
                inputScene,
                TestContext.Current.CancellationToken);

            // then
            (actualTileImage is not null).Should().Be(expectedIsRetried);
        }
    }
}
