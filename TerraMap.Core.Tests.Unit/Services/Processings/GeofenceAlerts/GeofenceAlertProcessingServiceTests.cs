// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geofences;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Core.Brokers.Geometries;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Models.Services.Foundations.GeofencePresences;
using TerraMap.Core.Models.Services.Foundations.GeofencePresences.Exceptions;
using TerraMap.Core.Services.Foundations.GeofencePresences;
using TerraMap.Core.Services.Processings.GeofenceAlerts;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Processings.GeofenceAlerts
{
    public partial class GeofenceAlertProcessingServiceTests
    {
        private readonly Mock<IGeofencePresenceService> geofencePresenceServiceMock;
        private readonly Mock<IGeometryBroker> geometryBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IGeofenceAlertProcessingService geofenceAlertProcessingService;

        public GeofenceAlertProcessingServiceTests()
        {
            this.geofencePresenceServiceMock = new Mock<IGeofencePresenceService>();
            this.geometryBrokerMock = new Mock<IGeometryBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.geofenceAlertProcessingService = new GeofenceAlertProcessingService(
                geofencePresenceService: this.geofencePresenceServiceMock.Object,
                geometryBroker: this.geometryBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new GeofencePresenceDependencyException(GetRandomString(), innerException),
                new GeofencePresenceServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static int GetRandomNumber() =>
            new IntRange(min: 2, max: 10).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static Expression<Func<GeofencePresence, bool>> SameGeofencePresenceAs(
            GeofencePresence expectedGeofencePresence)
        {
            return actualGeofencePresence =>
                IsSameGeofencePresence(actualGeofencePresence, expectedGeofencePresence);
        }

        private static bool IsSameGeofencePresence(
            GeofencePresence actualGeofencePresence,
            GeofencePresence expectedGeofencePresence)
        {
            actualGeofencePresence.Should().BeEquivalentTo(expectedGeofencePresence);

            return true;
        }

        private static VehicleLocation CreateRandomVehicleLocation()
        {
            return new VehicleLocation
            {
                VehicleId = GetRandomString(),

                Location = new Location
                {
                    Coordinate = new Coordinate { Latitude = 6.5, Longitude = 3.4 },
                    RecordedAt = DateTimeOffset.UtcNow
                }
            };
        }

        private static GeofencePresence CreateGeofencePresence(
            VehicleLocation vehicleLocation,
            params string[] geofenceIds)
        {
            return new GeofencePresence
            {
                VehicleId = vehicleLocation.VehicleId,
                RecordedAt = vehicleLocation.Location.RecordedAt,
                GeofenceIds = [.. geofenceIds]
            };
        }

        private static GeofencePresence CreatePreviousGeofencePresence(
            VehicleLocation vehicleLocation,
            params string[] geofenceIds)
        {
            return new GeofencePresence
            {
                VehicleId = vehicleLocation.VehicleId,
                RecordedAt = vehicleLocation.Location.RecordedAt.AddSeconds(-1),
                GeofenceIds = [.. geofenceIds]
            };
        }

        private static GeofenceAlertRequest CreateGeofenceAlertRequest(
            VehicleLocation vehicleLocation,
            params Geofence[] geofences)
        {
            return new GeofenceAlertRequest
            {
                Geofences = [.. geofences],
                VehicleLocations = [vehicleLocation],
                LeaveMarginInMeters = GetRandomNumber()
            };
        }

        private static GeofenceAlert CreateGeofenceAlert(
            GeofenceAlertType geofenceAlertType,
            Geofence geofence,
            VehicleLocation vehicleLocation)
        {
            return new GeofenceAlert
            {
                Type = geofenceAlertType,
                VehicleId = vehicleLocation.VehicleId,
                Geofence = geofence,
                Location = vehicleLocation.Location
            };
        }

        private static Geofence CreateAreaGeofence()
        {
            return new Geofence
            {
                Id = Guid.NewGuid().ToString(),

                Area = new Polygon
                {
                    OuterRing =
                    [
                        new Coordinate { Latitude = 6, Longitude = 3 },
                        new Coordinate { Latitude = 7, Longitude = 3 },
                        new Coordinate { Latitude = 7, Longitude = 4 }
                    ]
                }
            };
        }

        private void SetupGeofencePresence(string vehicleId, GeofencePresence geofencePresence)
        {
            this.geofencePresenceServiceMock.Setup(service =>
                service.RetrieveGeofencePresenceByVehicleIdAsync(vehicleId, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(geofencePresence);

            this.geofencePresenceServiceMock.Setup(service =>
                service.TryModifyGeofencePresenceAsync(
                    It.IsAny<GeofencePresence>(),
                    geofencePresence,
                    It.IsAny<CancellationToken>()))
                        .ReturnsAsync(true);
        }

        private void SetupContains(Geofence geofence, bool isInside)
        {
            this.geometryBrokerMock.Setup(broker =>
                broker.ContainsCoordinateAsync(geofence.Area, It.IsAny<Coordinate>()))
                    .ReturnsAsync(isInside);
        }

        private void VerifyContains(Geofence geofence, VehicleLocation vehicleLocation)
        {
            this.geometryBrokerMock.Verify(broker =>
                broker.ContainsCoordinateAsync(geofence.Area, vehicleLocation.Location.Coordinate),
                    Times.Once);
        }

        private void VerifyRetrieve(string vehicleId, Times times)
        {
            this.geofencePresenceServiceMock.Verify(service =>
                service.RetrieveGeofencePresenceByVehicleIdAsync(vehicleId, It.IsAny<CancellationToken>()),
                    times);
        }

        private void VerifyTryModify(
            GeofencePresence expectedGeofencePresence,
            GeofencePresence previousGeofencePresence,
            Times times)
        {
            this.geofencePresenceServiceMock.Verify(service =>
                service.TryModifyGeofencePresenceAsync(
                    It.Is(SameGeofencePresenceAs(expectedGeofencePresence)),
                    previousGeofencePresence,
                    It.IsAny<CancellationToken>()),
                        times);
        }

        private void VerifyNoOtherCalls()
        {
            this.geofencePresenceServiceMock.VerifyNoOtherCalls();
            this.geometryBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
