// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using Moq;
using TerraMap.Rendering.Raster.Brokers.Loggings;
using TerraMap.Rendering.Raster.Models.Services.Foundations.RasterTiles.Exceptions;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes.Exceptions;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces.Exceptions;
using TerraMap.Rendering.Raster.Services.Foundations.RasterTiles;
using TerraMap.Rendering.Raster.Services.Foundations.Scenes;
using TerraMap.Rendering.Raster.Services.Foundations.Surfaces;
using TerraMap.Rendering.Raster.Services.Orchestrations.Maps;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        private readonly Mock<ISceneService> sceneServiceMock;
        private readonly Mock<IRasterTileService> rasterTileServiceMock;
        private readonly Mock<ISurfaceService> surfaceServiceMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IMapOrchestrationService mapOrchestrationService;

        public MapOrchestrationServiceTests()
        {
            this.sceneServiceMock = new Mock<ISceneService>();
            this.rasterTileServiceMock = new Mock<IRasterTileService>();
            this.surfaceServiceMock = new Mock<ISurfaceService>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.mapOrchestrationService = new MapOrchestrationService(
                sceneService: this.sceneServiceMock.Object,
                rasterTileService: this.rasterTileServiceMock.Object,
                surfaceService: this.surfaceServiceMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new SceneValidationException(GetRandomString(), innerException),
                new SurfaceValidationException(GetRandomString(), innerException),
                new RasterTileValidationException(GetRandomString(), innerException),
                new RasterTileDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new SceneServiceException(GetRandomString(), innerException),
                new SurfaceServiceException(GetRandomString(), innerException),
                new RasterTileDependencyException(GetRandomString(), innerException),
                new RasterTileServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private void VerifyNoOtherCalls()
        {
            this.sceneServiceMock.VerifyNoOtherCalls();
            this.rasterTileServiceMock.VerifyNoOtherCalls();
            this.surfaceServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
