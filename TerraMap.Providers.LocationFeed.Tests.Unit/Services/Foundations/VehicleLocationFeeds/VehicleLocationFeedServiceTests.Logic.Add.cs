// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Providers.LocationFeed.Models.Brokers.VehicleLocationFeeds;

namespace TerraMap.Providers.LocationFeed.Tests.Unit.Services.Foundations.VehicleLocationFeeds
{
    public partial class VehicleLocationFeedServiceTests
    {
        [Fact]
        public async Task ShouldAddVehicleLocationsAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            DateTimeOffset time = DateTimeOffset.UtcNow;
            VehicleLocation otherLocation = CreateVehicleLocation("other", time);
            VehicleLocation oldLocation = CreateVehicleLocation("known", time.AddSeconds(-1));
            VehicleLocationState currentState = CreateState(otherLocation, oldLocation);
            long expectedVersion = currentState.Version + 1;

            List<VehicleLocation> inputVehicleLocations =
                [CreateVehicleLocation("known", time), CreateVehicleLocation("new", time)];

            List<VehicleLocation> expectedVehicleLocations = inputVehicleLocations.DeepClone();
            VehicleLocationState actualState = null;
            SetupState(currentState);

            this.vehicleLocationFeedBrokerMock.Setup(broker =>
                broker.TryUpdateStateAsync(It.IsAny<VehicleLocationState>(), currentState, cancellationToken))
                    .Callback((VehicleLocationState newState, VehicleLocationState _, CancellationToken _) =>
                        actualState = newState)
                    .ReturnsAsync(value: true);

            // when
            List<VehicleLocation> actualVehicleLocations =
                await this.vehicleLocationFeedService.AddVehicleLocationsAsync(
                    inputVehicleLocations,
                    cancellationToken);

            // then
            actualVehicleLocations.Should().BeEquivalentTo(expectedVehicleLocations);
            actualState.Version.Should().Be(expectedVersion);
            actualState.Entries.Should().HaveCount(3);
            actualState.Entries["other"].Should().BeSameAs(currentState.Entries["other"]);
            actualState.Entries["known"].Version.Should().Be(expectedVersion);
            actualState.Entries["known"].VehicleLocation.Should().BeSameAs(inputVehicleLocations[0]);
            actualState.Entries["new"].Version.Should().Be(expectedVersion);
            actualState.Entries["new"].VehicleLocation.Should().BeSameAs(inputVehicleLocations[1]);
            VerifyStateSelected(Times.Once());

            this.vehicleLocationFeedBrokerMock.Verify(broker =>
                broker.TryUpdateStateAsync(actualState, currentState, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
