// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Brokers.TileMemoryCaches;
using TerraMap.Core.Services.Foundations.TileMemoryCaches;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.TileMemoryCaches
{
    public partial class TileMemoryCacheServiceTests
    {
        private readonly Mock<ITileMemoryCacheBroker> tileMemoryCacheBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ITileMemoryCacheService tileMemoryCacheService;

        public TileMemoryCacheServiceTests()
        {
            this.tileMemoryCacheBrokerMock = new Mock<ITileMemoryCacheBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.tileMemoryCacheService = new TileMemoryCacheService(
                tileMemoryCacheBroker: this.tileMemoryCacheBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static TileCoordinate CreateRandomTileCoordinate() =>
            new Filler<TileCoordinate>().Create();

        private static Tile CreateRandomTile()
        {
            var filler = new Filler<Tile>();

            filler.Setup()
                .OnProperty(tile => tile.ExpiresDate).Use(DateTimeOffset.UtcNow);

            return filler.Create();
        }
    }
}
