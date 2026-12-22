// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using System.Threading;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Providers.Mapbox.Brokers.DateTimes;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxTiles;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxTiles
{
    public partial class MapboxTileServiceTests
    {
        private readonly Mock<IMapboxBroker> mapboxBrokerMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IMapboxTileService mapboxTileService;

        public MapboxTileServiceTests()
        {
            this.mapboxBrokerMock = new Mock<IMapboxBroker>();
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.mapboxTileService = new MapboxTileService(
                mapboxBroker: this.mapboxBrokerMock.Object,
                dateTimeBroker: this.dateTimeBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static int GetRandomNumber(int minimum, int maximum) =>
            new IntRange(minimum, maximum).GetValue();

        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: new DateTime()).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static TileCoordinate CreateRandomTileCoordinate()
        {
            int zoom = GetRandomNumber(minimum: 1, maximum: 19);

            return new TileCoordinate
            {
                Zoom = zoom,
                X = GetRandomNumber(minimum: 0, maximum: (1 << zoom) - 1),
                Y = GetRandomNumber(minimum: 0, maximum: (1 << zoom) - 1)
            };
        }

        private void SetupBrokerFailure(TileCoordinate tileCoordinate, Exception exception)
        {
            this.mapboxBrokerMock.Setup(broker =>
                broker.GetTileAsync(
                    tileCoordinate.Zoom,
                    tileCoordinate.X,
                    tileCoordinate.Y,
                    It.IsAny<CancellationToken>()))
                        .ThrowsAsync(exception);
        }

        private void VerifyBrokerCall(TileCoordinate tileCoordinate)
        {
            this.mapboxBrokerMock.Verify(broker =>
                broker.GetTileAsync(
                    tileCoordinate.Zoom,
                    tileCoordinate.X,
                    tileCoordinate.Y,
                    It.IsAny<CancellationToken>()),
                        Times.Once);
        }

        private void VerifyNoOtherCalls()
        {
            this.mapboxBrokerMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
