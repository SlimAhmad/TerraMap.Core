// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using KellermanSoftware.CompareNetObjects;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Renderers.Exceptions;
using TerraMap.Markers.Brokers.Loggings;
using TerraMap.Markers.Brokers.Maps;
using TerraMap.Markers.Services.Foundations.MarkerLayers;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.MarkerLayers
{
    public partial class MarkerLayerServiceTests
    {
        private readonly Mock<IMapBroker> mapBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IMarkerLayerService markerLayerService;

        public MarkerLayerServiceTests()
        {
            this.mapBrokerMock = new Mock<IMapBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.markerLayerService = new MarkerLayerService(
                mapBroker: this.mapBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Exception> RendererDependencyExceptions()
        {
            return new TheoryData<Exception>
            {
                new RendererDependencyException(),
                new RendererServiceException()
            };
        }

        private static List<MapFeature> CreateMapFeatures(MarkerAnnotation marker)
        {
            return
            [
                new MapFeature
                {
                    Id = marker.Id,
                    Geometry = marker.Coordinate,

                    Properties = new Dictionary<string, object>
                    {
                        ["image"] = marker.ImageId,
                        ["rotation"] = marker.Rotation.Value
                    }
                }
            ];
        }

        private static Expression<Func<T, bool>> SameAs<T>(T expected) =>
            actual => new CompareLogic().Compare(expected, actual).AreEqual;

        private void SetupIsLayerCreated(bool isLayerCreated)
        {
            this.mapBrokerMock.Setup(broker =>
                broker.SelectIsLayerCreatedAsync())
                    .ReturnsAsync(isLayerCreated);
        }

        private void VerifyIsLayerCreatedRead() =>
            this.mapBrokerMock.Verify(broker => broker.SelectIsLayerCreatedAsync(), Times.Once);

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static double GetRandomNumber() =>
            new IntRange(min: 2, max: 80).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static MarkerAnnotation CreateRandomMarker()
        {
            return new MarkerAnnotation
            {
                Id = GetRandomString(),

                Coordinate = new Coordinate
                {
                    Latitude = GetRandomNumber(),
                    Longitude = GetRandomNumber()
                },

                ImageId = GetRandomString(),
                Rotation = GetRandomNumber()
            };
        }

        private void VerifyNoOtherCalls()
        {
            this.mapBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private class RendererValidationException : Exception, IMapRendererValidationException
        { }

        private class RendererDependencyException : Exception, IMapRendererDependencyException
        { }

        private class RendererServiceException : Exception, IMapRendererServiceException
        { }
    }
}
