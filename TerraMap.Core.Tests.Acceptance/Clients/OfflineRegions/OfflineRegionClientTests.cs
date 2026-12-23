// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.OfflineRegions;
using TerraMap.Core.Tests.Acceptance.Brokers;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace TerraMap.Core.Tests.Acceptance.Clients.OfflineRegions
{
    public partial class OfflineRegionClientTests : IAsyncDisposable
    {
        private readonly WireMockServer wireMockServer;
        private readonly string tileStorageFolderPath;
        private readonly ClientBroker clientBroker;

        public OfflineRegionClientTests()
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

        private ClientBroker CreateClientBroker()
        {
            return new ClientBroker(
                tileServerUrl: this.wireMockServer.Url,
                timeout: TimeSpan.FromSeconds(5),
                tileStorageFilePath: Path.Combine(this.tileStorageFolderPath, "tiles.db"));
        }

        private int TileRequestCount => this.wireMockServer.LogEntries.Count();

        private void SetupTiles(DateTimeOffset expiresDate)
        {
            this.wireMockServer
                .Given(Request.Create().WithPath("/*").UsingGet())
                .RespondWith(Response.Create()
                    .WithHeader("Content-Type", "image/png")
                    .WithHeader("Expires", expiresDate.ToString("R"))
                    .WithBody(Encoding.UTF8.GetBytes("tile")));
        }

        // The whole world has one tile at zoom 0 and four at zoom 1.
        private static OfflineRegion CreateWorldRegion(int maximumZoom)
        {
            return new OfflineRegion
            {
                Id = Guid.NewGuid(),
                Name = "World",
                Bounds = new CoordinateBounds { South = -80, West = -179, North = 80, East = 179 },
                MinimumZoom = 0,
                MaximumZoom = maximumZoom
            };
        }
    }
}
