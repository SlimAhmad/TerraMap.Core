// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;

namespace TerraMap.Core.Tests.Unit.Clients.GeofenceAlerts
{
    public partial class GeofenceAlertClientTests
    {
        [Fact]
        public async Task ShouldRemoveVehicleByIdAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            string inputVehicleId = GetRandomString();
            List<string> returnedGeofenceIds = [GetRandomString()];
            List<string> expectedGeofenceIds = returnedGeofenceIds.DeepClone();

            this.geofenceAlertProcessingServiceMock.Setup(service =>
                service.RemoveVehicleByIdAsync(inputVehicleId, cancellationToken))
                    .ReturnsAsync(returnedGeofenceIds);

            // when
            List<string> actualGeofenceIds =
                await this.geofenceAlertClient.RemoveVehicleByIdAsync(inputVehicleId, cancellationToken);

            // then
            actualGeofenceIds.Should().BeEquivalentTo(expectedGeofenceIds);

            this.geofenceAlertProcessingServiceMock.Verify(service =>
                service.RemoveVehicleByIdAsync(inputVehicleId, cancellationToken),
                    Times.Once);

            this.geofenceAlertProcessingServiceMock.VerifyNoOtherCalls();
        }
    }
}
