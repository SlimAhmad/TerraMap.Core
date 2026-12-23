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
        public async Task ShouldRetrieveEveryKnownVehicleLocationAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            DateTimeOffset time = DateTimeOffset.UtcNow;
            VehicleLocation firstLocation = CreateVehicleLocation("first", time);
            VehicleLocation secondLocation = CreateVehicleLocation("second", time);
            VehicleLocation removedLocation = CreateVehicleLocation("removed", time);
            VehicleLocationState state = CreateState(firstLocation, secondLocation, removedLocation);
            state.Entries["removed"].IsRemoved = true;
            SetupState(state);

            var expectedUpdate = new VehicleLocationUpdate
            {
                Version = state.Version,
                VehicleLocations = [firstLocation, secondLocation]
            };

            // when
            VehicleLocationUpdate actualUpdate =
                await this.vehicleLocationFeedService.RetrieveVehicleLocationsAsync(
                    new VehicleLocationRequest(),
                    cancellationToken);

            // then
            actualUpdate.Should().BeEquivalentTo(expectedUpdate);
            VerifyStateSelected(Times.Once());
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveOnlyVehiclesThatChangedAfterVersionAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            DateTimeOffset time = DateTimeOffset.UtcNow;
            VehicleLocation movedLocation = CreateVehicleLocation("moved", time);

            VehicleLocationState state = CreateState(
                CreateVehicleLocation("parked", time),
                CreateVehicleLocation("removed before", time),
                CreateVehicleLocation("removed", time),
                movedLocation);

            var vehicleLocationRequest = new VehicleLocationRequest();
            vehicleLocationRequest.ChangedAfterVersion = state.Version - 1;
            state.Entries["parked"].Version = state.Version - 1;
            state.Entries["removed before"].Version = state.Version - 1;
            state.Entries["removed before"].IsRemoved = true;
            state.Entries["removed"].IsRemoved = true;
            SetupState(state);

            var expectedUpdate = new VehicleLocationUpdate
            {
                Version = state.Version,
                VehicleLocations = [movedLocation],
                RemovedVehicleIds = ["removed"]
            };

            // when
            VehicleLocationUpdate actualUpdate =
                await this.vehicleLocationFeedService.RetrieveVehicleLocationsAsync(
                    vehicleLocationRequest,
                    cancellationToken);

            // then
            actualUpdate.Should().BeEquivalentTo(expectedUpdate);
            VerifyStateSelected(Times.Once());
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldWaitForChangeOnRetrieveIfNothingChangedAfterVersionAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            VehicleLocation movedLocation =
                CreateVehicleLocation(GetRandomString(), DateTimeOffset.UtcNow);

            VehicleLocationState currentState = CreateState();
            VehicleLocationState nextState = CreateState(movedLocation);
            nextState.Version = currentState.Version + 1;
            nextState.Entries[movedLocation.VehicleId].Version = nextState.Version;
            var vehicleLocationRequest = new VehicleLocationRequest();
            vehicleLocationRequest.ChangedAfterVersion = currentState.Version;
            SetupState(currentState);

            this.vehicleLocationFeedBrokerMock.Setup(broker =>
                broker.SelectNextStateAsync(currentState, cancellationToken))
                    .ReturnsAsync(nextState);

            // when
            VehicleLocationUpdate actualUpdate =
                await this.vehicleLocationFeedService.RetrieveVehicleLocationsAsync(
                    vehicleLocationRequest,
                    cancellationToken);

            // then
            actualUpdate.Version.Should().Be(nextState.Version);
            actualUpdate.VehicleLocations.Should().ContainSingle().Which.Should().BeSameAs(movedLocation);
            VerifyStateSelected(Times.Once());

            this.vehicleLocationFeedBrokerMock.Verify(broker =>
                broker.SelectNextStateAsync(currentState, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
