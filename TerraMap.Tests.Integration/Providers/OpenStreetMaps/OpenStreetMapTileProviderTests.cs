// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using SkiaSharp;
using TerraMap.Abstractions.Tiles;
using TerraMap.Providers.OpenStreetMap;
using TerraMap.Providers.OpenStreetMap.Models.Configurations;
using TerraMap.Providers.OpenStreetMap.Models.Providers.Exceptions;
using TerraMap.Tests.Integration.Brokers;

namespace TerraMap.Tests.Integration.Providers.OpenStreetMaps
{
    [Collection(nameof(TileServerCollection))]
    public class OpenStreetMapTileProviderTests
    {
        private readonly TileServerBroker tileServerBroker;
        private readonly OpenStreetMapTileProvider openStreetMapTileProvider;

        public OpenStreetMapTileProviderTests(TileServerBroker tileServerBroker)
        {
            this.tileServerBroker = tileServerBroker;

            this.openStreetMapTileProvider = new OpenStreetMapTileProvider(new OpenStreetMapConfiguration
            {
                UserAgent = "TerraMapTests/1.0",
                TileUrlTemplate = tileServerBroker.TileUrlTemplate,
                Timeout = TimeSpan.FromSeconds(10)
            });
        }

        [Fact]
        public async Task ShouldGetTileFromTileServerAsync()
        {
            // given
            TileCoordinate inputTileCoordinate = CreateTileCoordinate(zoom: 3);

            // when
            Tile actualTile = await this.openStreetMapTileProvider.GetTileAsync(
                inputTileCoordinate,
                TestContext.Current.CancellationToken);

            // then
            using SKBitmap bitmap = SKBitmap.Decode(actualTile.Content);
            actualTile.ContentType.Should().Be("image/png");
            bitmap.Width.Should().Be(256);
            bitmap.GetPixel(x: 128, y: 128).Should().Be(TileFileBroker.GetTileColor(zoom: 3, x: 5, y: 2));
        }

        [Fact]
        public async Task ShouldGetNoTileIfTileServerDoesNotHaveItAsync()
        {
            // given
            TileCoordinate missingTileCoordinate = CreateTileCoordinate(zoom: TileFileBroker.MaximumZoom + 1);

            // when
            Tile actualTile = await this.openStreetMapTileProvider.GetTileAsync(
                missingTileCoordinate,
                TestContext.Current.CancellationToken);

            // then
            actualTile.Should().BeNull();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionWhileTileServerIsStoppedAsync()
        {
            // given
            TileCoordinate someTileCoordinate = CreateTileCoordinate(zoom: 3);
            await this.tileServerBroker.StopAsync(TestContext.Current.CancellationToken);

            // when
            ValueTask<Tile> getTileTask = this.openStreetMapTileProvider.GetTileAsync(
                someTileCoordinate,
                TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<OpenStreetMapTileProviderDependencyException>(getTileTask.AsTask);
            await this.tileServerBroker.StartAsync(TestContext.Current.CancellationToken);

            Tile actualTile = await this.openStreetMapTileProvider.GetTileAsync(
                someTileCoordinate,
                TestContext.Current.CancellationToken);

            actualTile.Should().NotBeNull();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionIfCallerCancelsAsync()
        {
            // given
            using var tokenSource = new CancellationTokenSource();

            // when
            ValueTask<Tile> getTileTask = this.openStreetMapTileProvider.GetTileAsync(
                CreateTileCoordinate(zoom: 3),
                tokenSource.Token);

            await tokenSource.CancelAsync();

            // then
            await Assert.ThrowsAnyAsync<OperationCanceledException>(getTileTask.AsTask);
        }

        private static TileCoordinate CreateTileCoordinate(int zoom) =>
            new TileCoordinate { Zoom = zoom, X = 5, Y = 2 };
    }
}
