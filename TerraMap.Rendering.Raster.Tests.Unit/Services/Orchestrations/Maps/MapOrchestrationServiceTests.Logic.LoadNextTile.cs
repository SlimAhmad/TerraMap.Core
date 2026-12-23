// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Foundations.Tiles.Exceptions;
using TerraMap.Rendering.Raster.Models.Services.Foundations.RasterTiles.Exceptions;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces.Exceptions;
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
                await this.mapOrchestrationService.LoadNextTileAsync(_ => { }, TestContext.Current.CancellationToken);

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
                await this.mapOrchestrationService.LoadNextTileAsync(_ => { }, TestContext.Current.CancellationToken);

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
                await this.mapOrchestrationService.LoadNextTileAsync(_ => { }, TestContext.Current.CancellationToken);

            // then
            actualIsLoaded.Should().BeTrue();

            this.surfaceServiceMock.Verify(service =>
                service.ModifyTileImageAsFailedAsync(tileImage, TestContext.Current.CancellationToken),
                    Times.Once);
        }

        [Theory]
        [MemberData(nameof(TileExceptions))]
        public async Task ShouldReportTileThatCannotBeLoadedAsync(Xeption tileException)
        {
            // given
            TileImage tileImage = CreateTileImage();
            SetupNextTileImage(tileImage);
            SetupTileException(tileException);
            var actualMapTileFailures = new List<MapTileFailure>();
            var expectedMapTileFailure = new MapTileFailure();
            expectedMapTileFailure.SourceId = tileImage.Key.SourceId;

            // when
            await this.mapOrchestrationService.LoadNextTileAsync(
                actualMapTileFailures.Add,
                TestContext.Current.CancellationToken);

            // then
            actualMapTileFailures.Should().BeEquivalentTo([expectedMapTileFailure]);
        }

        [Fact]
        public async Task ShouldReportStatusOfServerThatRefusesTileAsync()
        {
            // given
            TileImage tileImage = CreateTileImage();
            SetupNextTileImage(tileImage);

            var httpRequestException = new HttpRequestException(
                message: GetRandomString(),
                inner: null,
                statusCode: HttpStatusCode.TooManyRequests);

            SetupTileException(
                new RasterTileDependencyException(
                    message: GetRandomString(),
                    innerException: new Xeption(GetRandomString(), httpRequestException)));

            var actualMapTileFailures = new List<MapTileFailure>();

            var expectedMapTileFailure = new MapTileFailure
            {
                SourceId = tileImage.Key.SourceId,
                StatusCode = 429
            };

            // when
            await this.mapOrchestrationService.LoadNextTileAsync(
                actualMapTileFailures.Add,
                TestContext.Current.CancellationToken);

            // then
            actualMapTileFailures.Should().BeEquivalentTo([expectedMapTileFailure]);
        }

        [Fact]
        public async Task ShouldNotReportTileThatServerDoesNotHaveAsync()
        {
            // given
            SetupNextTileImage(CreateTileImage());

            SetupTileException(
                new RasterTileDependencyValidationException(
                    message: GetRandomString(),
                    innerException: new NotFoundTileException(message: GetRandomString())));

            var actualMapTileFailures = new List<MapTileFailure>();

            // when
            await this.mapOrchestrationService.LoadNextTileAsync(
                actualMapTileFailures.Add,
                TestContext.Current.CancellationToken);

            // then
            actualMapTileFailures.Should().BeEmpty();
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

        private void SetupTileException(Xeption tileException)
        {
            this.rasterTileServiceMock.Setup(service =>
                service.RetrieveTileAsync(
                    It.IsAny<string>(),
                    It.IsAny<TileCoordinate>(),
                    It.IsAny<CancellationToken>()))
                        .ThrowsAsync(tileException);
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
