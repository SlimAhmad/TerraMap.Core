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
        public async Task ShouldRetrieveGeofencesByLocationAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            List<Geofence> inputGeofences = [new Filler<Geofence>().Create()];
            LocationRequest inputLocationRequest = new Filler<LocationRequest>().WithDates().Create();
            List<Geofence> returnedValue = new Filler<Geofence>().Create(count: 3).ToList();
            List<Geofence> expectedValue = returnedValue.DeepClone();

            this.geofenceProcessingServiceMock.Setup(service =>
                service.RetrieveGeofencesByLocationAsync(inputGeofences, inputLocationRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            List<Geofence> actualValue =
                await this.geofenceClient.RetrieveGeofencesByLocationAsync(
                    inputGeofences,
                    inputLocationRequest,
                    cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.geofenceProcessingServiceMock.Verify(service =>
                service.RetrieveGeofencesByLocationAsync(inputGeofences, inputLocationRequest, cancellationToken),
                    Times.Once);

            this.geofenceProcessingServiceMock.VerifyNoOtherCalls();
        }
    }
}
