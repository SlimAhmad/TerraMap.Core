// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Maps;
using WireMock.ResponseBuilders;

namespace TerraMap.Rendering.Raster.Tests.Acceptance
{
    public sealed partial class RasterMapRendererTests
    {
        [Fact]
        public async Task ShouldReportTilesThatServerRefusesAsync()
        {
            // given
            ConcurrentQueue<MapTileFailure> mapTileFailures = ListenToTileFailures();
            SetupTiles(FirstSourceId, Response.Create().WithStatusCode(HttpStatusCode.TooManyRequests));

            // when
            await AddRasterLayerAsync(FirstSourceId);

            // then
            await WaitUntilAsync(() => mapTileFailures.IsEmpty is false);

            mapTileFailures.Should().OnlyContain(mapTileFailure =>
                mapTileFailure.SourceId == FirstSourceId && mapTileFailure.StatusCode == 429);
        }

        [Fact]
        public async Task ShouldNotReportTilesThatServerDoesNotHaveAsync()
        {
            // given
            ConcurrentQueue<MapTileFailure> mapTileFailures = ListenToTileFailures();
            SetupTiles(FirstSourceId, Response.Create().WithStatusCode(HttpStatusCode.NotFound));

            // when
            await AddRasterLayerAsync(FirstSourceId);
            await WaitForRequestsAsync($"/{FirstSourceId}/");

            // then
            mapTileFailures.Should().BeEmpty();
        }

        private ConcurrentQueue<MapTileFailure> ListenToTileFailures()
        {
            var mapTileFailures = new ConcurrentQueue<MapTileFailure>();
            this.rasterMapRenderer.TileFailed += (_, arguments) => mapTileFailures.Enqueue(arguments.TileFailure);

            return mapTileFailures;
        }

        // A failure would follow shortly after the answer of the server.
        private async ValueTask WaitForRequestsAsync(string path)
        {
            await WaitUntilAsync(() =>
                this.wireMockServer.LogEntries.Any(logEntry => logEntry.RequestMessage.Path.StartsWith(path)));

            await Task.Delay(millisecondsDelay: 1500, TestContext.Current.CancellationToken);
        }

        private static async ValueTask WaitUntilAsync(Func<bool> condition)
        {
            var stopwatch = Stopwatch.StartNew();

            while (condition() is false && stopwatch.Elapsed < TimeSpan.FromSeconds(30))
            {
                await Task.Delay(millisecondsDelay: 50, TestContext.Current.CancellationToken);
            }

            condition().Should().BeTrue();
        }
    }
}
