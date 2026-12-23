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
        public async Task ShouldRemoveVehicleLocationByIdAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            DateTimeOffset time = DateTimeOffset.UtcNow;
            VehicleLocation otherLocation = CreateVehicleLocation("other", time);
            VehicleLocation knownLocation = CreateVehicleLocation("known", time);
            VehicleLocationState currentState = CreateState(otherLocation, knownLocation);
            long expectedVersion = currentState.Version + 1;
            VehicleLocationState actualState = null;
            SetupState(currentState);

            this.vehicleLocationFeedBrokerMock.Setup(broker =>
                broker.TryUpdateStateAsync(It.IsAny<VehicleLocationState>(), currentState, cancellationToken))
                    .Callback((VehicleLocationState newState, VehicleLocationState _, CancellationToken _) =>
                        actualState = newState)
                    .ReturnsAsync(value: true);

            // when
            VehicleLocation actualVehicleLocation =
                await this.vehicleLocationFeedService.RemoveVehicleLocationByIdAsync(
                    vehicleId: "known",
                    cancellationToken);

            // then
            actualVehicleLocation.Should().BeSameAs(knownLocation);
            actualState.Version.Should().Be(expectedVersion);
            actualState.Entries["other"].Should().BeSameAs(currentState.Entries["other"]);
            actualState.Entries["known"].Version.Should().Be(expectedVersion);
            actualState.Entries["known"].IsRemoved.Should().BeTrue();
            actualState.Entries["known"].VehicleLocation.Should().BeSameAs(knownLocation);
            VerifyStateSelected(Times.Once());

            this.vehicleLocationFeedBrokerMock.Verify(broker =>
                broker.TryUpdateStateAsync(actualState, currentState, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRemoveNothingIfVehicleIsNotKnownAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            SetupState(CreateState());

            // when
            VehicleLocation actualVehicleLocation =
                await this.vehicleLocationFeedService.RemoveVehicleLocationByIdAsync(
                    vehicleId: GetRandomString(),
                    cancellationToken);

            // then
            actualVehicleLocation.Should().BeNull();
            VerifyStateSelected(Times.Once());
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRemoveNothingIfVehicleIsAlreadyRemovedAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            VehicleLocation removedLocation =
                CreateVehicleLocation(GetRandomString(), DateTimeOffset.UtcNow);

            VehicleLocationState currentState = CreateState(removedLocation);
            currentState.Entries[removedLocation.VehicleId].IsRemoved = true;
            SetupState(currentState);

            // when
            await this.vehicleLocationFeedService.RemoveVehicleLocationByIdAsync(
                removedLocation.VehicleId,
                cancellationToken);

            // then
            VerifyStateSelected(Times.Once());
            VerifyNoOtherCalls();
        }
    }
}
