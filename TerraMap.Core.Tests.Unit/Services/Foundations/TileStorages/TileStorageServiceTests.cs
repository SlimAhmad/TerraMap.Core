// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Brokers.TileStorages;
using TerraMap.Core.Services.Foundations.TileStorages;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.TileStorages
{
    public partial class TileStorageServiceTests
    {
        private readonly Mock<ITileStorageBroker> tileStorageBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ITileStorageService tileStorageService;

        public TileStorageServiceTests()
        {
            this.tileStorageBrokerMock = new Mock<ITileStorageBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.tileStorageService = new TileStorageService(
                tileStorageBroker: this.tileStorageBrokerMock.Object,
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
