// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Concurrent;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Maps;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace TerraMap.Blazor.Tests.Acceptance
{
    public abstract partial class WebMapRendererTests
    {
        [Fact]
        public async Task ShouldReportTilesThatServerRefusesAsync()
        {
            RequireDrawing();

            // given
            ConcurrentQueue<MapTileFailure> mapTileFailures = ListenToTileFailures();
            SetupTiles(FirstSourceId, Response.Create().WithStatusCode(HttpStatusCode.TooManyRequests));

            // when
            await AddRasterLayerAsync(FirstSourceId);

            // then
            await WaitUntilAsync(() => mapTileFailures.IsEmpty is false);

            mapTileFailures.Should().OnlyContain(mapTileFailure =>
                mapTileFailure.SourceId == FirstSourceId && mapTileFailure.StatusCode == null);
        }

        [Fact]
        public async Task ShouldNotReportTilesThatServerDoesNotHaveAsync()
        {
            RequireDrawing();

            // given
            ConcurrentQueue<MapTileFailure> mapTileFailures = ListenToTileFailures();
            SetupTiles(FirstSourceId, Response.Create().WithStatusCode(HttpStatusCode.NotFound));

            // when
            await AddRasterLayerAsync(FirstSourceId);
            await WaitForRequestsAsync($"/{FirstSourceId}/");

            // then
            mapTileFailures.Should().BeEmpty();
        }

        [Fact]
        public async Task ShouldReportTilesOfStyleThatServerRefusesAsync()
        {
            RequireDrawing();

            // given
            ConcurrentQueue<MapTileFailure> mapTileFailures = ListenToTileFailures();

            this.wireMockServer.Given(Request.Create().WithPath("/refused/*").UsingGet())
                .RespondWith(Response.Create()
                    .WithStatusCode(HttpStatusCode.TooManyRequests)
                        .WithHeader("Access-Control-Allow-Origin", "*"));

            // when
            await SetStyleOfServerAsync(path: "refused");

            // then
            await WaitUntilAsync(() => mapTileFailures.IsEmpty is false);

            mapTileFailures.Should().OnlyContain(mapTileFailure =>
                mapTileFailure.SourceId == "photos" && mapTileFailure.StatusCode == 429);
        }

        [Fact]
        public async Task ShouldNotReportTilesOfStyleThatServerDoesNotHaveAsync()
        {
            RequireDrawing();

            // given
            ConcurrentQueue<MapTileFailure> mapTileFailures = ListenToTileFailures();

            this.wireMockServer.Given(Request.Create().WithPath("/missing/*").UsingGet())
                .RespondWith(Response.Create()
                    .WithStatusCode(HttpStatusCode.NotFound)
                        .WithHeader("Access-Control-Allow-Origin", "*"));

            // when
            await SetStyleOfServerAsync(path: "missing");
            await WaitForRequestsAsync("/missing/");

            // then
            mapTileFailures.Should().BeEmpty();
        }

        private ConcurrentQueue<MapTileFailure> ListenToTileFailures()
        {
            var mapTileFailures = new ConcurrentQueue<MapTileFailure>();
            this.webMapRenderer.TileFailed += (_, arguments) => mapTileFailures.Enqueue(arguments.TileFailure);

            return mapTileFailures;
        }

        // A failure would follow shortly after the answer of the server.
        private async ValueTask WaitForRequestsAsync(string path)
        {
            await WaitUntilAsync(() =>
                this.wireMockServer.LogEntries.Any(logEntry => logEntry.RequestMessage.Path.StartsWith(path)));

            await Task.Delay(millisecondsDelay: 1500, TestContext.Current.CancellationToken);
        }

        private async ValueTask SetStyleOfServerAsync(string path)
        {
            var mapStyle = new MapStyle();

            mapStyle.StyleJson = $$"""
                {
                    "version": 8,
                    "sources": {
                        "photos": {
                            "type": "raster",
                            "tileSize": 256,
                            "tiles": [ "{{this.wireMockServer.Url}}/{{path}}/{z}/{x}/{y}.png" ]
                        }
                    },
                    "layers": [ { "id": "photos", "type": "raster", "source": "photos" } ]
                }
                """;

            await StyledMapRenderer.SetStyleAsync(mapStyle, TestContext.Current.CancellationToken);
        }
    }
}
