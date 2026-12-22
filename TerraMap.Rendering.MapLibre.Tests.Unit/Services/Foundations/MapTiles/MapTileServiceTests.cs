// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using System.Threading;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Clients.Capabilities.Exceptions;
using TerraMap.Core.Models.Clients.Tiles.Exceptions;
using TerraMap.Rendering.MapLibre.Brokers.Loggings;
using TerraMap.Rendering.MapLibre.Brokers.MapTiles;
using TerraMap.Rendering.MapLibre.Services.Foundations.MapTiles;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.MapTiles
{
    public partial class MapTileServiceTests
    {
        private readonly Mock<IMapTileBroker> mapTileBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IMapTileService mapTileService;

        public MapTileServiceTests()
        {
            this.mapTileBrokerMock = new Mock<IMapTileBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.mapTileService = new MapTileService(
                mapTileBroker: this.mapTileBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new TileClientDependencyException(GetRandomString(), innerException, innerException.Data),
                new TileClientServiceException(GetRandomString(), innerException, innerException.Data),
                new CapabilityClientDependencyException(GetRandomString(), innerException, innerException.Data),
                new CapabilityClientServiceException(GetRandomString(), innerException, innerException.Data)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static TileCoordinate CreateRandomTileCoordinate() =>
            new Filler<TileCoordinate>().Create();

        private void VerifyTileRequest()
        {
            this.mapTileBrokerMock.Verify(broker =>
                broker.GetTileAsync(It.IsAny<string>(), It.IsAny<TileCoordinate>(), It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        private void VerifyCapabilitiesRequest()
        {
            this.mapTileBrokerMock.Verify(broker =>
                broker.GetMapCapabilitiesAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        private void VerifyNoOtherCalls()
        {
            this.mapTileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
