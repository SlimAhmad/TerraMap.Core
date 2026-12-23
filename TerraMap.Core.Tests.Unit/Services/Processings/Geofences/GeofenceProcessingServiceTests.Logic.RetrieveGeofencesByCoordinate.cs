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
        public async Task ShouldRetrieveGeofencesByCoordinateAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Coordinate inputCoordinate = CreateRandomCoordinate();
            Geofence containingArea = CreateAreaGeofence();
            Geofence otherArea = CreateAreaGeofence();
            List<Geofence> inputGeofences = [otherArea, containingArea];

            this.geometryBrokerMock.Setup(broker =>
                broker.ContainsCoordinateAsync(containingArea.Area, inputCoordinate))
                    .ReturnsAsync(true);

            // when
            List<Geofence> actualGeofences =
                await this.geofenceProcessingService.RetrieveGeofencesByCoordinateAsync(
                    inputGeofences,
                    inputCoordinate,
                    cancellationToken);

            // then
            actualGeofences.Should().Equal(containingArea);

            this.geometryBrokerMock.Verify(broker =>
                broker.ContainsCoordinateAsync(It.IsAny<Polygon>(), inputCoordinate),
                    Times.Exactly(2));

            VerifyNoOtherCalls();
        }
    }
}
