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
        public async Task ShouldRemoveGeofencePresenceByVehicleIdAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            GeofencePresence randomGeofencePresence = CreateRandomGeofencePresence();
            GeofencePresence removedGeofencePresence = randomGeofencePresence;
            GeofencePresence expectedGeofencePresence = removedGeofencePresence.DeepClone();
            string inputVehicleId = randomGeofencePresence.VehicleId;

            this.geofencePresenceBrokerMock.Setup(broker =>
                broker.DeleteGeofencePresenceByVehicleIdAsync(inputVehicleId, cancellationToken))
                    .ReturnsAsync(removedGeofencePresence);

            // when
            GeofencePresence actualGeofencePresence =
                await this.geofencePresenceService.RemoveGeofencePresenceByVehicleIdAsync(
                    inputVehicleId,
                    cancellationToken);

            // then
            actualGeofencePresence.Should().BeEquivalentTo(expectedGeofencePresence);

            this.geofencePresenceBrokerMock.Verify(broker =>
                broker.DeleteGeofencePresenceByVehicleIdAsync(inputVehicleId, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
