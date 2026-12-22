// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Tiles;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace TerraMap.Core.Tests.Acceptance.Clients.Tiles
{
    public partial class TileClientTests
    {
        [Fact]
        public async Task ShouldRetrieveTileAsync()
        {
            // given
            TileCoordinate inputTileCoordinate = CreateRandomTileCoordinate();

            var expectedTile = new Tile
            {
                Coordinate = inputTileCoordinate,
                Content = Encoding.UTF8.GetBytes(Guid.NewGuid().ToString()),
                ContentType = "image/png",
                EntityTag = "\"v1\"",
                ExpiresDate = new DateTimeOffset(2030, 1, 2, 3, 4, 5, TimeSpan.Zero)
            };

            this.wireMockServer
                .Given(Request.Create().WithPath(GetTilePath(inputTileCoordinate)).UsingGet())
                .RespondWith(Response.Create()
                    .WithHeader("Content-Type", expectedTile.ContentType)
                    .WithHeader("ETag", expectedTile.EntityTag)
                    .WithHeader("Expires", expectedTile.ExpiresDate.Value.ToString("R"))
                    .WithBody(expectedTile.Content));

            // when
            Tile actualTile = await this.clientBroker.RetrieveTileAsync(
                inputTileCoordinate,
                TestContext.Current.CancellationToken);

            // then
            actualTile.Should().BeEquivalentTo(expectedTile);
        }
    }
}
