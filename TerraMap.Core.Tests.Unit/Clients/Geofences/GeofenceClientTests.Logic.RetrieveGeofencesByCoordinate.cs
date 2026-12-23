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
using Tynamix.ObjectFiller;

namespace TerraMap.Core.Tests.Unit.Clients.Geofences
{
    public partial class GeofenceClientTests
    {
        [Fact]
        public async Task ShouldRetrieveGeofencesByCoordinateAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            List<Geofence> inputGeofences = [new Filler<Geofence>().Create()];
            Coordinate inputCoordinate = new Filler<Coordinate>().Create();
            List<Geofence> returnedValue = new Filler<Geofence>().Create(count: 3).ToList();
            List<Geofence> expectedValue = returnedValue.DeepClone();

            this.geofenceProcessingServiceMock.Setup(service =>
                service.RetrieveGeofencesByCoordinateAsync(inputGeofences, inputCoordinate, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            List<Geofence> actualValue =
                await this.geofenceClient.RetrieveGeofencesByCoordinateAsync(
                    inputGeofences,
                    inputCoordinate,
                    cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.geofenceProcessingServiceMock.Verify(service =>
                service.RetrieveGeofencesByCoordinateAsync(inputGeofences, inputCoordinate, cancellationToken),
                    Times.Once);

            this.geofenceProcessingServiceMock.VerifyNoOtherCalls();
        }
    }
}
