// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Moq;
using TerraMap.Abstractions.Geofences;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Core.Brokers.Geometries;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Models.Services.Foundations.Locations.Exceptions;
using TerraMap.Core.Services.Foundations.Locations;
using TerraMap.Core.Services.Processings.Geofences;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Processings.Geofences
{
    public partial class GeofenceProcessingServiceTests
    {
        private readonly Mock<ILocationService> locationServiceMock;
        private readonly Mock<IGeometryBroker> geometryBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IGeofenceProcessingService geofenceProcessingService;

        public GeofenceProcessingServiceTests()
        {
            this.locationServiceMock = new Mock<ILocationService>();
            this.geometryBrokerMock = new Mock<IGeometryBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.geofenceProcessingService = new GeofenceProcessingService(
                locationService: this.locationServiceMock.Object,
                geometryBroker: this.geometryBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new LocationValidationException(GetRandomString(), innerException),
                new LocationDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new LocationDependencyException(GetRandomString(), innerException),
                new LocationServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static int GetRandomNumber() =>
            new IntRange(min: 2, max: 10).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static LocationRequest CreateRandomLocationRequest() =>
            new Filler<LocationRequest>().WithDates().Create();

        private static Coordinate CreateRandomCoordinate() =>
            new Coordinate { Latitude = 6.5, Longitude = 3.4 };

        private static List<Geofence> CreateRandomGeofences() =>
            [CreateAreaGeofence(), CreateCircleGeofence(radiusInMeters: GetRandomNumber())];

        private static Geofence CreateAreaGeofence() =>
            new Geofence { Id = GetRandomString(), Area = CreatePolygon() };

        private static Polygon CreatePolygon()
        {
            var polygon = new Polygon();

            polygon.OuterRing =
            [
                new Coordinate { Latitude = 6, Longitude = 3 },
                new Coordinate { Latitude = 7, Longitude = 3 },
                new Coordinate { Latitude = 7, Longitude = 4 }
            ];

            return polygon;
        }

        private static Geofence CreateCircleGeofence(double radiusInMeters)
        {
            return new Geofence
            {
                Id = GetRandomString(),
                Center = new Coordinate { Latitude = 6.4, Longitude = 3.3 },
                RadiusInMeters = radiusInMeters
            };
        }

        private void VerifyNoOtherCalls()
        {
            this.locationServiceMock.VerifyNoOtherCalls();
            this.geometryBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
