// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Tiles;
using TerraMap.Providers.Mapbox.Models.Configurations;
using TerraMap.Providers.Mapbox.Models.Providers.Exceptions;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace TerraMap.Providers.Mapbox.Tests.Acceptance
{
    public sealed class MapboxTileProviderTests : IDisposable
    {
        private const string AccessToken = "pk.test";
        private readonly WireMockServer wireMockServer;
        private readonly MapboxTileProvider mapboxTileProvider;

        public MapboxTileProviderTests()
        {
            this.wireMockServer = WireMockServer.Start();

            var mapboxConfiguration = new MapboxConfiguration
            {
                AccessToken = AccessToken,
                StyleOwner = "fleet",
                StyleId = "night",
                BaseUrl = this.wireMockServer.Url,
                Timeout = TimeSpan.FromSeconds(1)
            };

            this.mapboxTileProvider = new MapboxTileProvider(mapboxConfiguration);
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
            Tile actualTile = await this.mapboxTileProvider.GetTileAsync(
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
                .Query["access_token"].Should().Equal(AccessToken);
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnGetIfServerRejectsRequestAsync()
        {
            // given
            SetupResponse(Response.Create().WithStatusCode(HttpStatusCode.BadRequest));

            // when
            ValueTask<Tile> getTileTask = this.mapboxTileProvider.GetTileAsync(
                CreateTileCoordinate(),
                TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<MapboxTileProviderValidationException>(getTileTask.AsTask);
        }

        [Theory]
        [InlineData(HttpStatusCode.Unauthorized)]
        [InlineData(HttpStatusCode.NotFound)]
        [InlineData(HttpStatusCode.TooManyRequests)]
        [InlineData(HttpStatusCode.InternalServerError)]
        public async Task ShouldThrowDependencyExceptionOnGetIfServerFailsAsync(HttpStatusCode statusCode)
        {
            // given
            SetupResponse(Response.Create().WithStatusCode(statusCode));

            // when
            ValueTask<Tile> getTileTask = this.mapboxTileProvider.GetTileAsync(
                CreateTileCoordinate(),
                TestContext.Current.CancellationToken);

            // then
            MapboxTileProviderDependencyException actualMapboxTileProviderDependencyException =
                await Assert.ThrowsAsync<MapboxTileProviderDependencyException>(getTileTask.AsTask);

            actualMapboxTileProviderDependencyException.ToString().Should().NotContain(AccessToken);
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnGetIfServerIsTooSlowAsync()
        {
            // given
            SetupResponse(Response.Create().WithDelay(TimeSpan.FromSeconds(3)));

            // when
            ValueTask<Tile> getTileTask = this.mapboxTileProvider.GetTileAsync(
                CreateTileCoordinate(),
                TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<MapboxTileProviderDependencyException>(getTileTask.AsTask);
        }

        public void Dispose()
        {
            this.mapboxTileProvider.Dispose();
            this.wireMockServer.Stop();
            this.wireMockServer.Dispose();
        }

        private static TileCoordinate CreateTileCoordinate() =>
            new TileCoordinate { Zoom = 10, X = 511, Y = 340 };

        private void SetupResponse(IResponseBuilder responseBuilder)
        {
            this.wireMockServer
                .Given(Request.Create().WithPath("/styles/v1/fleet/night/tiles/512/10/511/340").UsingGet())
                .RespondWith(responseBuilder);
        }
    }
}
