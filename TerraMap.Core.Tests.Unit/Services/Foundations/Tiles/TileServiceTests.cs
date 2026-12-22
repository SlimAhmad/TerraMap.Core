// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Brokers.Tiles;
using TerraMap.Core.Services.Foundations.Tiles;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.Tiles
{
    public partial class TileServiceTests
    {
        private readonly Mock<ITileBroker> tileBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ITileService tileService;

        public TileServiceTests()
        {
            this.tileBrokerMock = new Mock<ITileBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.tileService = new TileService(
                tileBroker: this.tileBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Exception> ProviderFailures()
        {
            return new TheoryData<Exception>
            {
                new FakeTileProviderDependencyException(GetRandomString()),
                new FakeTileProviderServiceException(GetRandomString())
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static int GetRandomNumber(int minimum, int maximum) =>
            new IntRange(minimum, maximum).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static TileCapabilities CreateTileCapabilities() =>
            new TileCapabilities { MinimumZoom = 0, MaximumZoom = 30 };

        private static TileCoordinate CreateRandomTileCoordinate()
        {
            int zoom = GetRandomNumber(minimum: 1, maximum: 20);

            return new TileCoordinate
            {
                Zoom = zoom,
                X = GetRandomNumber(minimum: 0, maximum: (1 << zoom) - 1),
                Y = GetRandomNumber(minimum: 0, maximum: (1 << zoom) - 1)
            };
        }

        private static Tile CreateRandomTile(TileCoordinate tileCoordinate)
        {
            var filler = new Filler<Tile>();

            filler.Setup()
                .OnProperty(tile => tile.Coordinate).Use(tileCoordinate)
                .OnProperty(tile => tile.ExpiresDate).Use(DateTimeOffset.UtcNow);

            return filler.Create();
        }
    }
}
