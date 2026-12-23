// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Renderers.Exceptions;
using TerraMap.Markers.Brokers.Geometries;
using TerraMap.Markers.Brokers.Loggings;
using TerraMap.Markers.Brokers.Maps;
using TerraMap.Markers.Models.Routes;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses;
using TerraMap.Markers.Services.Foundations.RouteLayers;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.RouteLayers
{
    public partial class RouteLayerServiceTests
    {
        private const string MarkerId = "car";
        private readonly Mock<IMapBroker> mapBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IRouteLayerService routeLayerService;

        public RouteLayerServiceTests()
        {
            this.mapBrokerMock = new Mock<IMapBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.routeLayerService = new RouteLayerService(
                mapBroker: this.mapBrokerMock.Object,
                geometryBroker: new GeometryBroker(),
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

        private static MarkerRoute CreateMarkerRoute()
        {
            return new MarkerRoute
            {
                MarkerId = MarkerId,

                Coordinates =
                [
                    new Coordinate { Latitude = 0, Longitude = 0 },
                    new Coordinate { Latitude = 0, Longitude = 0.02 }
                ]
            };
        }

        private static RouteProgress CreateRouteProgress()
        {
            var routeProgress = new RouteProgress
            {
                Route = CreateMarkerRoute(),
                TravelledFraction = 0.5
            };

            return routeProgress;
        }

        private static Expression<Func<List<Coordinate>, bool>> IsSecondHalfOfRoute() =>
            coordinates => coordinates.Count == 2
                && Math.Abs(coordinates[0].Longitude - 0.01) < 0.000001
                && coordinates[1].Longitude == 0.02;

        private void SetupIsRouteCreated(bool isRouteCreated)
        {
            this.mapBrokerMock.Setup(broker =>
                broker.SelectIsRouteCreatedAsync(MarkerId))
                    .ReturnsAsync(isRouteCreated);
        }

        private void VerifyIsRouteCreatedRead() =>
            this.mapBrokerMock.Verify(broker => broker.SelectIsRouteCreatedAsync(MarkerId), Times.Once);

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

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
