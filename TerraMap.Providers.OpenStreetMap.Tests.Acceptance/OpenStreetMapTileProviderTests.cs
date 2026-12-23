// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Tiles;
using TerraMap.Providers.OpenStreetMap.Models.Configurations;
using TerraMap.Providers.OpenStreetMap.Models.Providers.Exceptions;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace TerraMap.Providers.OpenStreetMap.Tests.Acceptance
{
    public sealed class OpenStreetMapTileProviderTests : IDisposable
    {
        private const string UserAgent = "TerraMapTests/1.0";
        private readonly WireMockServer wireMockServer;
        private readonly OpenStreetMapTileProvider openStreetMapTileProvider;

        public OpenStreetMapTileProviderTests()
        {
            this.wireMockServer = WireMockServer.Start();

            var openStreetMapConfiguration = new OpenStreetMapConfiguration
            {
                UserAgent = UserAgent,
                TileUrlTemplate = this.wireMockServer.Url + "/{z}/{x}/{y}.png",
                Timeout = TimeSpan.FromSeconds(5)
            };

            this.openStreetMapTileProvider = new OpenStreetMapTileProvider(openStreetMapConfiguration);
        }

        [Fact]
        public async Task ShouldGetTileAsync()
        {
            // given
            TileCoordinate inputTileCoordinate = CreateTileCoordinate();
            byte[] expectedContent = Encoding.UTF8.GetBytes(Guid.NewGuid().ToString());

            SetupResponse(Response.Create()
                .WithHeader("Content-Type", "image/png")
                .WithHeader("ETag", "\"v1\"")
                .WithHeader("Cache-Control", "max-age=3600")
                .WithBody(expectedContent));

            // when
            Tile actualTile = await this.openStreetMapTileProvider.GetTileAsync(
                inputTileCoordinate,
                TestContext.Current.CancellationToken);

            // then
            actualTile.Coordinate.Should().BeEquivalentTo(inputTileCoordinate);
            actualTile.Content.Should().Equal(expectedContent);
            actualTile.ContentType.Should().Be("image/png");
            actualTile.EntityTag.Should().Be("\"v1\"");

            actualTile.ExpiresDate.Should().BeCloseTo(
                DateTimeOffset.UtcNow.AddHours(1),
                precision: TimeSpan.FromSeconds(30));

            this.wireMockServer.LogEntries.Single().RequestMessage
                .Headers["User-Agent"].Should().Equal(UserAgent);
        }

        [Fact]
        public async Task ShouldUnpackTileThatServerCompressedAsync()
        {
            // given
            byte[] expectedContent = Encoding.UTF8.GetBytes(Guid.NewGuid().ToString());

            SetupResponse(Response.Create()
                .WithHeader("Content-Type", "image/png")
                .WithHeader("Content-Encoding", "gzip")
                .WithBody(Compress(expectedContent)));

            // when
            Tile actualTile = await this.openStreetMapTileProvider.GetTileAsync(
                CreateTileCoordinate(),
                TestContext.Current.CancellationToken);

            // then
            actualTile.Content.Should().Equal(expectedContent);
        }

        [Fact]
        public async Task ShouldGetNoTileIfServerHasNoTileAsync()
        {
            // given
            SetupResponse(Response.Create().WithStatusCode(HttpStatusCode.NotFound));

            // when
            Tile actualTile = await this.openStreetMapTileProvider.GetTileAsync(
                CreateTileCoordinate(),
                TestContext.Current.CancellationToken);

            // then
            actualTile.Should().BeNull();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnGetIfServerRejectsRequestAsync()
        {
            // given
            SetupResponse(Response.Create().WithStatusCode(HttpStatusCode.BadRequest));

            // when
            ValueTask<Tile> getTileTask = this.openStreetMapTileProvider.GetTileAsync(
                CreateTileCoordinate(),
                TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<OpenStreetMapTileProviderValidationException>(getTileTask.AsTask);
        }

        [Theory]
        [InlineData(HttpStatusCode.Forbidden)]
        [InlineData(HttpStatusCode.TooManyRequests)]
        [InlineData(HttpStatusCode.InternalServerError)]
        public async Task ShouldThrowDependencyExceptionOnGetIfServerFailsAsync(HttpStatusCode statusCode)
        {
            // given
            SetupResponse(Response.Create().WithStatusCode(statusCode));

            // when
            ValueTask<Tile> getTileTask = this.openStreetMapTileProvider.GetTileAsync(
                CreateTileCoordinate(),
                TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<OpenStreetMapTileProviderDependencyException>(getTileTask.AsTask);
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnGetIfServerIsTooSlowAsync()
        {
            // given
            SetupResponse(Response.Create().WithDelay(TimeSpan.FromSeconds(8)));

            // when
            ValueTask<Tile> getTileTask = this.openStreetMapTileProvider.GetTileAsync(
                CreateTileCoordinate(),
                TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<OpenStreetMapTileProviderDependencyException>(getTileTask.AsTask);
        }

        public void Dispose()
        {
            this.openStreetMapTileProvider.Dispose();
            this.wireMockServer.Stop();
            this.wireMockServer.Dispose();
        }

        private static byte[] Compress(byte[] content)
        {
            using var compressedContent = new MemoryStream();

            using (var gzipStream = new GZipStream(compressedContent, CompressionMode.Compress))
            {
                gzipStream.Write(content);
            }

            return compressedContent.ToArray();
        }

        private static TileCoordinate CreateTileCoordinate() =>
            new TileCoordinate { Zoom = 10, X = 511, Y = 340 };

        private void SetupResponse(IResponseBuilder responseBuilder)
        {
            this.wireMockServer
                .Given(Request.Create().WithPath("/10/511/340.png").UsingGet())
                .RespondWith(responseBuilder);
        }
    }
}
