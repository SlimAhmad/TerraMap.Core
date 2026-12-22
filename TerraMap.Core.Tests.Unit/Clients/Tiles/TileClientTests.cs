// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Clients.Tiles;
using TerraMap.Core.Services.Foundations.Tiles;
using Tynamix.ObjectFiller;

namespace TerraMap.Core.Tests.Unit.Clients.Tiles
{
    public partial class TileClientTests
    {
        private readonly Mock<ITileService> tileServiceMock;
        private readonly ITileClient tileClient;

        public TileClientTests()
        {
            this.tileServiceMock = new Mock<ITileService>();

            ServiceProvider serviceProvider = new ServiceCollection()
                .AddTransient(_ => this.tileServiceMock.Object)
                    .BuildServiceProvider();

            this.tileClient = new TileClient(serviceProvider);
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static Tile CreateRandomTile()
        {
            var filler = new Filler<Tile>();

            filler.Setup()
                .OnProperty(tile => tile.ExpiresDate).Use(DateTimeOffset.UtcNow);

            return filler.Create();
        }
    }
}
