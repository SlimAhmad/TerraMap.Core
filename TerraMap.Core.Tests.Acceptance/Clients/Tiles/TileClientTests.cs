// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Tests.Acceptance.Brokers;
using Tynamix.ObjectFiller;
using WireMock.Server;

namespace TerraMap.Core.Tests.Acceptance.Clients.Tiles
{
    public partial class TileClientTests : IAsyncDisposable
    {
        private readonly WireMockServer wireMockServer;
        private readonly ClientBroker clientBroker;

        public TileClientTests()
        {
            this.wireMockServer = WireMockServer.Start();

            this.clientBroker = new ClientBroker(
                tileServerUrl: this.wireMockServer.Url,
                timeout: TimeSpan.FromSeconds(1));
        }

        public async ValueTask DisposeAsync()
        {
            await this.clientBroker.DisposeAsync();
            this.wireMockServer.Stop();
            this.wireMockServer.Dispose();
        }

        private static int GetRandomNumber() =>
            new IntRange(min: 0, max: 1023).GetValue();

        private static TileCoordinate CreateRandomTileCoordinate() =>
            new TileCoordinate { Zoom = 10, X = GetRandomNumber(), Y = GetRandomNumber() };

        private static string GetTilePath(TileCoordinate tileCoordinate) =>
            $"/{tileCoordinate.Zoom}/{tileCoordinate.X}/{tileCoordinate.Y}.png";
    }
}
