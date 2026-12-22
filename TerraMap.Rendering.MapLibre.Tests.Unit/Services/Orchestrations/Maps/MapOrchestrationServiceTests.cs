// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using Moq;
using TerraMap.Rendering.MapLibre.Brokers.Loggings;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.MapTiles.Exceptions;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes.Exceptions;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Surfaces.Exceptions;
using TerraMap.Rendering.MapLibre.Services.Foundations.MapTiles;
using TerraMap.Rendering.MapLibre.Services.Foundations.Scenes;
using TerraMap.Rendering.MapLibre.Services.Foundations.Surfaces;
using TerraMap.Rendering.MapLibre.Services.Orchestrations.Maps;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        private readonly Mock<ISceneService> sceneServiceMock;
        private readonly Mock<IMapTileService> mapTileServiceMock;
        private readonly Mock<ISurfaceService> surfaceServiceMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IMapOrchestrationService mapOrchestrationService;

        public MapOrchestrationServiceTests()
        {
            this.sceneServiceMock = new Mock<ISceneService>();
            this.mapTileServiceMock = new Mock<IMapTileService>();
            this.surfaceServiceMock = new Mock<ISurfaceService>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.mapOrchestrationService = new MapOrchestrationService(
                sceneService: this.sceneServiceMock.Object,
                mapTileService: this.mapTileServiceMock.Object,
                surfaceService: this.surfaceServiceMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new SceneValidationException(GetRandomString(), innerException),
                new SceneDependencyValidationException(GetRandomString(), innerException),
                new SurfaceValidationException(GetRandomString(), innerException),
                new MapTileValidationException(GetRandomString(), innerException),
                new MapTileDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new SceneDependencyException(GetRandomString(), innerException),
                new SceneServiceException(GetRandomString(), innerException),
                new SurfaceServiceException(GetRandomString(), innerException),
                new MapTileDependencyException(GetRandomString(), innerException),
                new MapTileServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private void VerifyNoOtherCalls()
        {
            this.sceneServiceMock.VerifyNoOtherCalls();
            this.mapTileServiceMock.VerifyNoOtherCalls();
            this.surfaceServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
