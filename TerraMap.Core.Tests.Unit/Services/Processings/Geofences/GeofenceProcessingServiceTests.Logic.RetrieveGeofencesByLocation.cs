// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Geofences;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;

namespace TerraMap.Core.Tests.Unit.Services.Processings.Geofences
{
    public partial class GeofenceProcessingServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveGeofencesByLocationAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            LocationRequest inputLocationRequest = CreateRandomLocationRequest();
            var location = new Location();
            location.Coordinate = new Coordinate { Latitude = 6.5, Longitude = 3.4 };
            Geofence containingArea = CreateAreaGeofence();
            Geofence otherArea = CreateAreaGeofence();
            Geofence containingCircle = CreateCircleGeofence(radiusInMeters: 100);
            Geofence otherCircle = CreateCircleGeofence(radiusInMeters: 99.5);

            List<Geofence> inputGeofences =
                [containingArea, otherArea, containingCircle, otherCircle];

            this.locationServiceMock.Setup(service =>
                service.RetrieveLocationAsync(inputLocationRequest, cancellationToken))
                    .ReturnsAsync(location);

            this.geometryBrokerMock.Setup(broker =>
                broker.ContainsCoordinateAsync(containingArea.Area, location.Coordinate))
                    .ReturnsAsync(true);

            this.geometryBrokerMock.Setup(broker =>
                broker.GetDistanceInMetersAsync(It.IsAny<Coordinate>(), location.Coordinate))
                    .ReturnsAsync(100);

            // when
            List<Geofence> actualGeofences =
                await this.geofenceProcessingService.RetrieveGeofencesByLocationAsync(
                    inputGeofences,
                    inputLocationRequest,
                    cancellationToken);

            // then
            actualGeofences.Should().Equal(containingArea, containingCircle);

            this.locationServiceMock.Verify(service =>
                service.RetrieveLocationAsync(inputLocationRequest, cancellationToken),
                    Times.Once);

            this.geometryBrokerMock.Verify(broker =>
                broker.ContainsCoordinateAsync(It.IsAny<Polygon>(), location.Coordinate),
                    Times.Exactly(2));

            this.geometryBrokerMock.Verify(broker =>
                broker.GetDistanceInMetersAsync(It.IsAny<Coordinate>(), location.Coordinate),
                    Times.Exactly(2));

            VerifyNoOtherCalls();
        }
    }
}
