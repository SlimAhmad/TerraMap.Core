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

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task ShouldKeepNewestVehicleLocationOnAddIfLocationIsNotNewerAsync(int seconds)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            string vehicleId = GetRandomString();
            DateTimeOffset time = DateTimeOffset.UtcNow;
            VehicleLocation newestLocation = CreateVehicleLocation(vehicleId, time);
            VehicleLocation lateLocation = CreateVehicleLocation(vehicleId, time.AddSeconds(seconds));
            SetupState(CreateState(newestLocation));

            // when
            List<VehicleLocation> actualVehicleLocations =
                await this.vehicleLocationFeedService.AddVehicleLocationsAsync(
                    [lateLocation],
                    cancellationToken);

            // then
            actualVehicleLocations.Should().ContainSingle().Which.Should().BeSameAs(newestLocation);
            VerifyStateSelected(Times.Once());
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldKeepNewestVehicleLocationOnAddIfListIsOutOfOrderAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            string vehicleId = GetRandomString();
            DateTimeOffset time = DateTimeOffset.UtcNow;
            VehicleLocation newestLocation = CreateVehicleLocation(vehicleId, time);
            VehicleLocation lateLocation = CreateVehicleLocation(vehicleId, time.AddSeconds(-1));
            SetupState(CreateState());

            this.vehicleLocationFeedBrokerMock.Setup(broker =>
                broker.TryUpdateStateAsync(
                    It.IsAny<VehicleLocationState>(),
                    It.IsAny<VehicleLocationState>(),
                    cancellationToken))
                        .ReturnsAsync(value: true);

            // when
            List<VehicleLocation> actualVehicleLocations =
                await this.vehicleLocationFeedService.AddVehicleLocationsAsync(
                    [newestLocation, lateLocation],
                    cancellationToken);

            // then
            actualVehicleLocations.Should().HaveCount(2).And.OnlyContain(vehicleLocation =>
                ReferenceEquals(vehicleLocation, newestLocation));
        }

        [Fact]
        public async Task ShouldAddVehicleLocationsToNewestStateIfAnotherCallerChangedItAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            DateTimeOffset time = DateTimeOffset.UtcNow;
            VehicleLocationState currentState = CreateState();
            VehicleLocationState changedState = CreateState(CreateVehicleLocation("other", time));
            VehicleLocationState actualState = null;

            this.vehicleLocationFeedBrokerMock.SetupSequence(broker =>
                broker.SelectStateAsync(cancellationToken))
                    .ReturnsAsync(currentState)
                    .ReturnsAsync(changedState);

            this.vehicleLocationFeedBrokerMock.Setup(broker =>
                broker.TryUpdateStateAsync(It.IsAny<VehicleLocationState>(), currentState, cancellationToken))
                    .ReturnsAsync(value: false);

            this.vehicleLocationFeedBrokerMock.Setup(broker =>
                broker.TryUpdateStateAsync(It.IsAny<VehicleLocationState>(), changedState, cancellationToken))
                    .Callback((VehicleLocationState newState, VehicleLocationState _, CancellationToken _) =>
                        actualState = newState)
                    .ReturnsAsync(value: true);

            // when
            await this.vehicleLocationFeedService.AddVehicleLocationsAsync(
                [CreateVehicleLocation("new", time)],
                cancellationToken);

            // then
            actualState.Should().NotBeNull();
            actualState.Version.Should().Be(changedState.Version + 1);
            actualState.Entries.Keys.Should().BeEquivalentTo("other", "new");
            VerifyStateSelected(Times.Exactly(2));

            this.vehicleLocationFeedBrokerMock.Verify(broker =>
                broker.TryUpdateStateAsync(
                    It.IsAny<VehicleLocationState>(),
                    It.IsAny<VehicleLocationState>(),
                    cancellationToken),
                        Times.Exactly(2));

            VerifyNoOtherCalls();
        }
    }
}
