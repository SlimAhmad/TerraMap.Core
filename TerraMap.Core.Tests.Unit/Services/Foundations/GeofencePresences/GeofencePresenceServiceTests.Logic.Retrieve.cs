// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Core.Models.Services.Foundations.GeofencePresences;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.GeofencePresences
{
    public partial class GeofencePresenceServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveGeofencePresenceByVehicleIdAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            GeofencePresence randomGeofencePresence = CreateRandomGeofencePresence();
            GeofencePresence retrievedGeofencePresence = randomGeofencePresence;
            GeofencePresence expectedGeofencePresence = retrievedGeofencePresence.DeepClone();
            string inputVehicleId = randomGeofencePresence.VehicleId;

            this.geofencePresenceBrokerMock.Setup(broker =>
                broker.SelectGeofencePresenceByVehicleIdAsync(inputVehicleId, cancellationToken))
                    .ReturnsAsync(retrievedGeofencePresence);

            // when
            GeofencePresence actualGeofencePresence =
                await this.geofencePresenceService.RetrieveGeofencePresenceByVehicleIdAsync(
                    inputVehicleId,
                    cancellationToken);

            // then
            actualGeofencePresence.Should().BeEquivalentTo(expectedGeofencePresence);

            this.geofencePresenceBrokerMock.Verify(broker =>
                broker.SelectGeofencePresenceByVehicleIdAsync(inputVehicleId, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
