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
using TerraMap.Rendering.Raster.Brokers.Loggings;
using TerraMap.Rendering.Raster.Brokers.RasterTiles;
using TerraMap.Rendering.Raster.Services.Foundations.RasterTiles;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.RasterTiles
{
    public partial class RasterTileServiceTests
    {
        private readonly Mock<IRasterTileBroker> rasterTileBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IRasterTileService rasterTileService;

        public RasterTileServiceTests()
        {
            this.rasterTileBrokerMock = new Mock<IRasterTileBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.rasterTileService = new RasterTileService(
                rasterTileBroker: this.rasterTileBrokerMock.Object,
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
            this.rasterTileBrokerMock.Verify(broker =>
                broker.GetTileAsync(It.IsAny<string>(), It.IsAny<TileCoordinate>(), It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        private void VerifyCapabilitiesRequest()
        {
            this.rasterTileBrokerMock.Verify(broker =>
                broker.GetMapCapabilitiesAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        private void VerifyNoOtherCalls()
        {
            this.rasterTileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
