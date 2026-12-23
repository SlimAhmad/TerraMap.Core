// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Tests.Acceptance.Brokers;
using Tynamix.ObjectFiller;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace TerraMap.Core.Tests.Acceptance.Clients.Tiles
{
    public partial class TileClientTests : IAsyncDisposable
    {
        private readonly WireMockServer wireMockServer;
        private readonly string tileStorageFolderPath;
        private readonly ClientBroker clientBroker;

        public TileClientTests()
        {
            this.wireMockServer = WireMockServer.Start();

            this.tileStorageFolderPath = Directory.CreateTempSubdirectory("terramap-").FullName;
            this.clientBroker = CreateClientBroker();
        }

        public async ValueTask DisposeAsync()
        {
            await this.clientBroker.DisposeAsync();
            this.wireMockServer.Stop();
            this.wireMockServer.Dispose();
            Directory.Delete(this.tileStorageFolderPath, recursive: true);
        }

        private string TileStorageFilePath =>
            Path.Combine(this.tileStorageFolderPath, "tiles.db");

        private ClientBroker CreateClientBroker()
        {
            return new ClientBroker(
                tileServerUrl: this.wireMockServer.Url,
                timeout: TimeSpan.FromSeconds(5),
                tileStorageFilePath: TileStorageFilePath);
        }

        private Tile SetupTile(TileCoordinate tileCoordinate, DateTimeOffset expiresDate)
        {
            var tile = new Tile
            {
                Coordinate = tileCoordinate,
                Content = Encoding.UTF8.GetBytes(Guid.NewGuid().ToString()),
                ContentType = "image/png",
                EntityTag = "\"v1\"",
                ExpiresDate = expiresDate
            };

            this.wireMockServer
                .Given(Request.Create().WithPath(GetTilePath(tileCoordinate)).UsingGet())
                .RespondWith(Response.Create()
                    .WithHeader("Content-Type", tile.ContentType)
                    .WithHeader("ETag", tile.EntityTag)
                    .WithHeader("Expires", expiresDate.ToString("R"))
                    .WithBody(tile.Content));

            return tile;
        }

        // The Expires header has no fractions of a second.
        private static DateTimeOffset GetDateTimeOffsetInDays(int days)
        {
            long currentSeconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            return DateTimeOffset.FromUnixTimeSeconds(currentSeconds).AddDays(days);
        }

        private static int GetRandomNumber() =>
            new IntRange(min: 0, max: 1023).GetValue();

        private static TileCoordinate CreateRandomTileCoordinate() =>
            new TileCoordinate { Zoom = 10, X = GetRandomNumber(), Y = GetRandomNumber() };

        private static string GetTilePath(TileCoordinate tileCoordinate) =>
            $"/{tileCoordinate.Zoom}/{tileCoordinate.X}/{tileCoordinate.Y}.png";
    }
}
