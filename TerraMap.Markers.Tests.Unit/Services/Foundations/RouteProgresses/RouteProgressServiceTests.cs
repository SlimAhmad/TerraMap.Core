// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Markers.Brokers.Geometries;
using TerraMap.Markers.Brokers.Loggings;
using TerraMap.Markers.Brokers.RouteProgresses;
using TerraMap.Markers.Models.Routes;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses;
using TerraMap.Markers.Services.Foundations.RouteProgresses;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.RouteProgresses
{
    public partial class RouteProgressServiceTests
    {
        private const string MarkerId = "car";

        /// <summary>
        /// The length of 0.01 degrees at the equator.
        /// </summary>
        private const double SegmentLengthInMeters = 1111.95;

        private readonly Mock<IRouteProgressBroker> routeProgressBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IRouteProgressService routeProgressService;

        public RouteProgressServiceTests()
        {
            this.routeProgressBrokerMock = new Mock<IRouteProgressBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.routeProgressService = new RouteProgressService(
                routeProgressBroker: this.routeProgressBrokerMock.Object,
                geometryBroker: new GeometryBroker(),
                loggingBroker: this.loggingBrokerMock.Object);
        }

        /// <summary>
        /// Creates a route along the equator with four parts of the same length.
        /// </summary>
        private static MarkerRoute CreateMarkerRoute()
        {
            return new MarkerRoute
            {
                MarkerId = MarkerId,

                Coordinates =
                [
                    CreateCoordinate(latitude: 0, longitude: 0),
                    CreateCoordinate(latitude: 0, longitude: 0.01),
                    CreateCoordinate(latitude: 0, longitude: 0.02),
                    CreateCoordinate(latitude: 0, longitude: 0.03),
                    CreateCoordinate(latitude: 0, longitude: 0.04)
                ]
            };
        }

        private static List<MarkerAnnotation> CreateMarkers(double longitude, double latitude = 0) =>
            [new MarkerAnnotation { Id = MarkerId, Coordinate = CreateCoordinate(latitude, longitude) }];

        private static Coordinate CreateCoordinate(double latitude, double longitude) =>
            new Coordinate { Latitude = latitude, Longitude = longitude };

        private void SetupRouteProgress(double travelledFraction, MarkerRoute markerRoute = null)
        {
            var routeProgress = new RouteProgress
            {
                Route = markerRoute ?? CreateMarkerRoute(),
                TravelledDistanceInMeters = travelledFraction * SegmentLengthInMeters * 4,
                TravelledFraction = travelledFraction
            };

            this.routeProgressBrokerMock.Setup(broker =>
                broker.SelectRouteProgressByMarkerIdAsync(MarkerId))
                    .ReturnsAsync(routeProgress);
        }

        private void VerifyRouteProgressRead()
        {
            this.routeProgressBrokerMock.Verify(broker =>
                broker.SelectRouteProgressByMarkerIdAsync(MarkerId),
                    Times.Once);
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private void VerifyNoOtherCalls()
        {
            this.routeProgressBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
