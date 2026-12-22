// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using System.Threading;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Providers.OpenStreetMap.Brokers.DateTimes;
using TerraMap.Providers.OpenStreetMap.Brokers.Loggings;
using TerraMap.Providers.OpenStreetMap.Brokers.OpenStreetMaps;
using TerraMap.Providers.OpenStreetMap.Services.Foundations.OpenStreetMapTiles;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.OpenStreetMap.Tests.Unit.Services.Foundations.OpenStreetMapTiles
{
    public partial class OpenStreetMapTileServiceTests
    {
        private readonly Mock<IOpenStreetMapBroker> openStreetMapBrokerMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IOpenStreetMapTileService openStreetMapTileService;

        public OpenStreetMapTileServiceTests()
        {
            this.openStreetMapBrokerMock = new Mock<IOpenStreetMapBroker>();
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.openStreetMapTileService = new OpenStreetMapTileService(
                openStreetMapBroker: this.openStreetMapBrokerMock.Object,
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
            this.openStreetMapBrokerMock.Setup(broker =>
                broker.GetTileAsync(
                    tileCoordinate.Zoom,
                    tileCoordinate.X,
                    tileCoordinate.Y,
                    It.IsAny<CancellationToken>()))
                        .ThrowsAsync(exception);
        }

        private void VerifyBrokerCall(TileCoordinate tileCoordinate)
        {
            this.openStreetMapBrokerMock.Verify(broker =>
                broker.GetTileAsync(
                    tileCoordinate.Zoom,
                    tileCoordinate.X,
                    tileCoordinate.Y,
                    It.IsAny<CancellationToken>()),
                        Times.Once);
        }

        private void VerifyNoOtherCalls()
        {
            this.openStreetMapBrokerMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
