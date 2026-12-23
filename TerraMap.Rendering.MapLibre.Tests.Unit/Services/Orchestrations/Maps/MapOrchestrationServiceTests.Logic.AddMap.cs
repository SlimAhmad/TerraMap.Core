// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Foundations.Tiles.Exceptions;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.MapTiles.Exceptions;
using TerraMap.Rendering.MapLibre.Styles.Models;
using Xeptions;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldListenToTileRequestsBeforeAddingMapAsync()
        {
            // given
            var inputMapState = new MapState();
            var calls = new List<string>();

            this.sceneServiceMock.Setup(service =>
                service.ListenToTileRequestsAsync(
                    It.IsAny<Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>>>(),
                    TestContext.Current.CancellationToken))
                        .Callback(() => calls.Add("listen"));

            this.sceneServiceMock.Setup(service =>
                service.AddStateAsync(inputMapState, TestContext.Current.CancellationToken))
                    .Callback(() => calls.Add("add"));

            // when
            await this.mapOrchestrationService.AddMapAsync(inputMapState, TestContext.Current.CancellationToken);

            // then
            calls.Should().Equal("listen", "add");
        }

        [Fact]
        public async Task ShouldAnswerTileRequestWithTileAsync()
        {
            // given
            SceneTileRequest sceneTileRequest = CreateRandomSceneTileRequest();
            var tile = new Tile();
            tile.Content = [1, 2, 3];

            this.mapTileServiceMock.Setup(service =>
                service.RetrieveTileAsync(
                    sceneTileRequest.SourceId,
                    sceneTileRequest.TileCoordinate,
                    TestContext.Current.CancellationToken))
                        .ReturnsAsync(tile);

            // when
            SceneTileResponse actualSceneTileResponse = await RequestTileAsync(sceneTileRequest);

            // then
            actualSceneTileResponse.IsSuccessful.Should().BeTrue();
            actualSceneTileResponse.Content.Should().BeSameAs(tile.Content);
        }

        [Fact]
        public async Task ShouldAnswerTileRequestWithFailureIfTileCannotBeRetrievedAsync()
        {
            // given
            SceneTileRequest sceneTileRequest = CreateRandomSceneTileRequest();

            this.mapTileServiceMock.Setup(service =>
                service.RetrieveTileAsync(
                    It.IsAny<string>(),
                    It.IsAny<TileCoordinate>(),
                    It.IsAny<CancellationToken>()))
                        .ThrowsAsync(new Xeption(GetRandomString()));

            // when
            SceneTileResponse actualSceneTileResponse = await RequestTileAsync(sceneTileRequest);

            // then
            actualSceneTileResponse.IsSuccessful.Should().BeFalse();
            actualSceneTileResponse.Content.Should().BeNull();
        }

        [Fact]
        public async Task ShouldAnswerTileRequestWithNothingIfServerHasNoTileAsync()
        {
            // given
            SceneTileRequest sceneTileRequest = CreateRandomSceneTileRequest();

            var mapTileDependencyValidationException =
                new MapTileDependencyValidationException(
                    message: GetRandomString(),
                    innerException: new NotFoundTileException(message: GetRandomString()));

            this.mapTileServiceMock.Setup(service =>
                service.RetrieveTileAsync(
                    It.IsAny<string>(),
                    It.IsAny<TileCoordinate>(),
                    It.IsAny<CancellationToken>()))
                        .ThrowsAsync(mapTileDependencyValidationException);

            // when
            SceneTileResponse actualSceneTileResponse = await RequestTileAsync(sceneTileRequest);

            // then
            actualSceneTileResponse.IsSuccessful.Should().BeTrue();
            actualSceneTileResponse.Content.Should().BeNull();
        }

        private static SceneTileRequest CreateRandomSceneTileRequest()
        {
            return new SceneTileRequest
            {
                SourceId = GetRandomString(),
                TileCoordinate = new TileCoordinate()
            };
        }

        private async Task<SceneTileResponse> RequestTileAsync(SceneTileRequest sceneTileRequest)
        {
            Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>> tileRequestHandler = null;

            this.sceneServiceMock.Setup(service =>
                service.ListenToTileRequestsAsync(
                    It.IsAny<Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>>>(),
                    It.IsAny<CancellationToken>()))
                        .Callback((
                            Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>> handler,
                            CancellationToken _) => tileRequestHandler = handler);

            await this.mapOrchestrationService.AddMapAsync(new MapState(), TestContext.Current.CancellationToken);

            return await tileRequestHandler(sceneTileRequest, TestContext.Current.CancellationToken);
        }
    }
}
