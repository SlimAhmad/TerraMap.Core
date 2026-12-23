// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Core.Models.Services.Foundations.GeofencePresences;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.GeofencePresences
{
    public partial class GeofencePresenceServiceTests
    {
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ShouldAddGeofencePresenceIfVehicleIsNewAsync(bool expectedResult)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            GeofencePresence inputGeofencePresence = CreateRandomGeofencePresence();
            GeofencePresence noGeofencePresence = null;

            this.geofencePresenceBrokerMock.Setup(broker =>
                broker.TryInsertGeofencePresenceAsync(inputGeofencePresence, cancellationToken))
                    .ReturnsAsync(expectedResult);

            // when
            bool actualResult = await this.geofencePresenceService.TryModifyGeofencePresenceAsync(
                inputGeofencePresence,
                noGeofencePresence,
                cancellationToken);

            // then
            actualResult.Should().Be(expectedResult);

            this.geofencePresenceBrokerMock.Verify(broker =>
                broker.TryInsertGeofencePresenceAsync(inputGeofencePresence, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ShouldReplacePreviousGeofencePresenceAsync(bool expectedResult)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            GeofencePresence inputGeofencePresence = CreateRandomGeofencePresence();

            GeofencePresence previousGeofencePresence =
                CreateRandomGeofencePresence(inputGeofencePresence.VehicleId);

            this.geofencePresenceBrokerMock.Setup(broker =>
                broker.TryUpdateGeofencePresenceAsync(
                    inputGeofencePresence,
                    previousGeofencePresence,
                    cancellationToken))
                    .ReturnsAsync(expectedResult);

            // when
            bool actualResult = await this.geofencePresenceService.TryModifyGeofencePresenceAsync(
                inputGeofencePresence,
                previousGeofencePresence,
                cancellationToken);

            // then
            actualResult.Should().Be(expectedResult);

            this.geofencePresenceBrokerMock.Verify(broker =>
                broker.TryUpdateGeofencePresenceAsync(
                    inputGeofencePresence,
                    previousGeofencePresence,
                    cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
