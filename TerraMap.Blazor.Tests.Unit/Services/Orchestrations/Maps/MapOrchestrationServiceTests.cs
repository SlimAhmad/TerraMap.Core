// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Blazor.Brokers.Loggings;
using TerraMap.Blazor.Models.Renderers;
using TerraMap.Blazor.Models.Services.Foundations.MapTiles.Exceptions;
using TerraMap.Blazor.Models.Services.Foundations.Scenes.Exceptions;
using TerraMap.Blazor.Services.Foundations.MapTiles;
using TerraMap.Blazor.Services.Foundations.Scenes;
using TerraMap.Blazor.Services.Orchestrations.Maps;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Blazor.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        private readonly Mock<ISceneService> sceneServiceMock;
        private readonly Mock<IMapTileService> mapTileServiceMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IMapOrchestrationService mapOrchestrationService;

        public MapOrchestrationServiceTests()
        {
            this.sceneServiceMock = new Mock<ISceneService>();
            this.mapTileServiceMock = new Mock<IMapTileService>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.mapOrchestrationService = new MapOrchestrationService(
                sceneService: this.sceneServiceMock.Object,
                mapTileService: this.mapTileServiceMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new SceneValidationException(GetRandomString(), innerException),
                new SceneDependencyValidationException(GetRandomString(), innerException),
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
                new MapTileDependencyException(GetRandomString(), innerException),
                new MapTileServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static WebMapOverlay CreateRandomWebMapOverlay()
        {
            var mapAnchor = new MapAnchor();
            mapAnchor.Coordinate = CreateRandomCoordinate();

            return new WebMapOverlay
            {
                Id = GetRandomString(),
                Element = new ElementReference(GetRandomString()),
                Anchor = mapAnchor
            };
        }

        private static ScreenPoint CreateRandomScreenPoint() =>
            new ScreenPoint(X: GetRandomNumber(), Y: GetRandomNumber());

        private static Coordinate CreateRandomCoordinate()
        {
            return new Coordinate
            {
                Latitude = GetRandomNumber(),
                Longitude = GetRandomNumber()
            };
        }

        private static double GetRandomNumber() =>
            new IntRange(min: 2, max: 10).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static FeatureCamera CreateRandomFeatureCamera()
        {
            return new FeatureCamera
            {
                Zoom = new IntRange(min: 1, max: 20).GetValue(),
                Pitch = new IntRange(min: 0, max: 60).GetValue(),
                BearingPropertyName = GetRandomString()
            };
        }

        private void VerifyNoOtherCalls()
        {
            this.sceneServiceMock.VerifyNoOtherCalls();
            this.mapTileServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
