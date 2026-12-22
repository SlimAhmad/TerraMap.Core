// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.Raster.Models.Services.Foundations.RasterTiles.Exceptions;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces.Exceptions;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces;
using Xeptions;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldLoadNextTileAsync()
        {
            // given
            TileImage tileImage = CreateTileImage();
            var tile = new Tile();
            SetupNextTileImage(tileImage);

            this.rasterTileServiceMock.Setup(service =>
                service.RetrieveTileAsync(
                    tileImage.Key.SourceId,
                    It.Is<TileCoordinate>(tileCoordinate =>
                        tileCoordinate.Zoom == tileImage.Key.Zoom
                            && tileCoordinate.X == tileImage.Key.X
                            && tileCoordinate.Y == tileImage.Key.Y),
                    TestContext.Current.CancellationToken))
                        .ReturnsAsync(tile);

            // when
            bool actualIsLoaded =
                await this.mapOrchestrationService.LoadNextTileAsync(TestContext.Current.CancellationToken);

            // then
            actualIsLoaded.Should().BeTrue();

            this.surfaceServiceMock.Verify(service =>
                service.ModifyTileImageAsync(tileImage, tile, TestContext.Current.CancellationToken),
                    Times.Once);
        }

        [Fact]
        public async Task ShouldNotLoadTileIfNoneIsMissingAsync()
        {
            // given
            TileImage noTileImage = null;
            SetupNextTileImage(noTileImage);

            // when
            bool actualIsLoaded =
                await this.mapOrchestrationService.LoadNextTileAsync(TestContext.Current.CancellationToken);

            // then
            actualIsLoaded.Should().BeFalse();
            this.rasterTileServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(TileExceptions))]
        public async Task ShouldMarkTileAsFailedIfItCannotBeLoadedAsync(Xeption tileException)
        {
            // given
            TileImage tileImage = CreateTileImage();
            SetupNextTileImage(tileImage);

            this.rasterTileServiceMock.Setup(service =>
                service.RetrieveTileAsync(
                    It.IsAny<string>(),
                    It.IsAny<TileCoordinate>(),
                    It.IsAny<CancellationToken>()))
                        .ThrowsAsync(tileException);

            // when
            bool actualIsLoaded =
                await this.mapOrchestrationService.LoadNextTileAsync(TestContext.Current.CancellationToken);

            // then
            actualIsLoaded.Should().BeTrue();

            this.surfaceServiceMock.Verify(service =>
                service.ModifyTileImageAsFailedAsync(tileImage, TestContext.Current.CancellationToken),
                    Times.Once);
        }

        public static TheoryData<Xeption> TileExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new RasterTileValidationException(GetRandomString(), innerException),
                new RasterTileDependencyValidationException(GetRandomString(), innerException),
                new RasterTileDependencyException(GetRandomString(), innerException),
                new RasterTileServiceException(GetRandomString(), innerException),
                new SurfaceValidationException(GetRandomString(), innerException),
                new SurfaceServiceException(GetRandomString(), innerException)
            };
        }

        private static TileImage CreateTileImage() =>
            new TileImage { Key = new TileImageKey(GetRandomString(), Zoom: 3, X: 1, Y: 2) };

        private void SetupNextTileImage(TileImage tileImage)
        {
            var scene = new Scene();

            this.sceneServiceMock.Setup(service =>
                service.RetrieveSceneAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(scene);

            this.surfaceServiceMock.Setup(service =>
                service.AddNextTileImageAsync(scene, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(tileImage);
        }
    }
}
