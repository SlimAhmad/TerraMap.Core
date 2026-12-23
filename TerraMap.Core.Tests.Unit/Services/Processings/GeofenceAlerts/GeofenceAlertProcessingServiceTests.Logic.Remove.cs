// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Core.Models.Services.Foundations.GeofencePresences;

namespace TerraMap.Core.Tests.Unit.Services.Processings.GeofenceAlerts
{
    public partial class GeofenceAlertProcessingServiceTests
    {
        [Fact]
        public async Task ShouldRemoveVehicleByIdAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            GeofencePresence removedGeofencePresence =
                CreateGeofencePresence(CreateRandomVehicleLocation(), GetRandomString(), GetRandomString());

            List<string> expectedGeofenceIds = [.. removedGeofencePresence.GeofenceIds];
            string inputVehicleId = removedGeofencePresence.VehicleId;

            this.geofencePresenceServiceMock.Setup(service =>
                service.RemoveGeofencePresenceByVehicleIdAsync(inputVehicleId, cancellationToken))
                    .ReturnsAsync(removedGeofencePresence);

            // when
            List<string> actualGeofenceIds =
                await this.geofenceAlertProcessingService.RemoveVehicleByIdAsync(
                    inputVehicleId,
                    cancellationToken);

            // then
            actualGeofenceIds.Should().Equal(expectedGeofenceIds);

            this.geofencePresenceServiceMock.Verify(service =>
                service.RemoveGeofencePresenceByVehicleIdAsync(inputVehicleId, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldReturnNoGeofencesOnRemoveIfVehicleIsUnknownAsync()
        {
            // given
            string unknownVehicleId = GetRandomString();

            // when
            List<string> actualGeofenceIds =
                await this.geofenceAlertProcessingService.RemoveVehicleByIdAsync(
                    unknownVehicleId,
                    TestContext.Current.CancellationToken);

            // then
            actualGeofenceIds.Should().BeEmpty();
        }
    }
}
