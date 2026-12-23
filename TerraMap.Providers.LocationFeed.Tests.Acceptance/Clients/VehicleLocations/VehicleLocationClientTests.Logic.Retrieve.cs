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
using TerraMap.Abstractions.VehicleLocations;

namespace TerraMap.Providers.LocationFeed.Tests.Acceptance.Clients.VehicleLocations
{
    public sealed partial class VehicleLocationClientTests
    {
        [Fact]
        public async Task ShouldRetrieveNewestLocationOfEveryVehicleAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            DateTimeOffset time = DateTimeOffset.UtcNow;
            VehicleLocation firstVehicleLocation = CreateVehicleLocation(vehicleId: "first", recordedAt: time);
            VehicleLocation secondVehicleLocation = CreateVehicleLocation(vehicleId: "second", recordedAt: time);

            VehicleLocation lateVehicleLocation =
                CreateVehicleLocation(vehicleId: "first", recordedAt: time.AddSeconds(-5));

            await this.vehicleLocationFeedProvider.AddVehicleLocationsAsync(
                [firstVehicleLocation, secondVehicleLocation],
                cancellationToken);

            await this.vehicleLocationFeedProvider.AddVehicleLocationsAsync(
                [lateVehicleLocation],
                cancellationToken);

            // when
            VehicleLocationUpdate actualVehicleLocationUpdate =
                await this.terraMapClient.VehicleLocationClient.RetrieveVehicleLocationsAsync(
                    new VehicleLocationRequest(),
                    cancellationToken);

            // then
            actualVehicleLocationUpdate.VehicleLocations.Should().BeEquivalentTo(
                [firstVehicleLocation, secondVehicleLocation]);

            actualVehicleLocationUpdate.RemovedVehicleIds.Should().BeEmpty();
        }

        [Fact]
        public async Task ShouldWaitForVehiclesThatChangedAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            DateTimeOffset time = DateTimeOffset.UtcNow;

            VehicleLocation movedVehicleLocation =
                CreateVehicleLocation(vehicleId: "moving", recordedAt: time.AddSeconds(1));

            await this.vehicleLocationFeedProvider.AddVehicleLocationsAsync(
                [
                    CreateVehicleLocation(vehicleId: "moving", recordedAt: time),
                    CreateVehicleLocation(vehicleId: "parked", recordedAt: time)
                ],
                cancellationToken);

            VehicleLocationUpdate firstVehicleLocationUpdate =
                await this.terraMapClient.VehicleLocationClient.RetrieveVehicleLocationsAsync(
                    new VehicleLocationRequest(),
                    cancellationToken);

            var vehicleLocationRequest = new VehicleLocationRequest();
            vehicleLocationRequest.ChangedAfterVersion = firstVehicleLocationUpdate.Version;

            // when
            Task<VehicleLocationUpdate> retrieveVehicleLocationsTask =
                this.terraMapClient.VehicleLocationClient.RetrieveVehicleLocationsAsync(
                    vehicleLocationRequest,
                    cancellationToken).AsTask();

            bool isWaiting = retrieveVehicleLocationsTask.IsCompleted is false;

            await this.vehicleLocationFeedProvider.AddVehicleLocationsAsync(
                [movedVehicleLocation],
                cancellationToken);

            VehicleLocationUpdate actualVehicleLocationUpdate = await retrieveVehicleLocationsTask;

            // then
            isWaiting.Should().BeTrue();
            actualVehicleLocationUpdate.VehicleLocations.Should().BeEquivalentTo([movedVehicleLocation]);
        }

        [Fact]
        public async Task ShouldReportRemovedVehicleAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            await this.vehicleLocationFeedProvider.AddVehicleLocationsAsync(
                [CreateVehicleLocation(vehicleId: "offline", recordedAt: DateTimeOffset.UtcNow)],
                cancellationToken);

            VehicleLocationUpdate firstVehicleLocationUpdate =
                await this.terraMapClient.VehicleLocationClient.RetrieveVehicleLocationsAsync(
                    new VehicleLocationRequest(),
                    cancellationToken);

            var vehicleLocationRequest = new VehicleLocationRequest();
            vehicleLocationRequest.ChangedAfterVersion = firstVehicleLocationUpdate.Version;

            await this.vehicleLocationFeedProvider.RemoveVehicleLocationByIdAsync(
                vehicleId: "offline",
                cancellationToken);

            // when
            VehicleLocationUpdate actualVehicleLocationUpdate =
                await this.terraMapClient.VehicleLocationClient.RetrieveVehicleLocationsAsync(
                    vehicleLocationRequest,
                    cancellationToken);

            // then
            actualVehicleLocationUpdate.VehicleLocations.Should().BeEmpty();
            actualVehicleLocationUpdate.RemovedVehicleIds.Should().BeEquivalentTo(["offline"]);
        }

        [Fact]
        public async Task ShouldKeepNewestLocationsOfManyVehiclesThatReportAtTheSameTimeAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            DateTimeOffset time = DateTimeOffset.UtcNow;
            int vehicleCount = 200;
            int locationCount = 20;

            IEnumerable<Task> reportingVehicles = Enumerable.Range(start: 0, vehicleCount).Select(vehicleNumber =>
                Task.Run(async () =>
                {
                    foreach (int second in Enumerable.Range(start: 1, locationCount).Reverse())
                    {
                        await this.vehicleLocationFeedProvider.AddVehicleLocationsAsync(
                            [CreateVehicleLocation($"vehicle-{vehicleNumber}", time.AddSeconds(second))],
                            cancellationToken);
                    }
                },
                cancellationToken));

            List<VehicleLocation> expectedVehicleLocations = Enumerable.Range(start: 0, vehicleCount)
                .Select(vehicleNumber =>
                    CreateVehicleLocation($"vehicle-{vehicleNumber}", time.AddSeconds(locationCount)))
                        .ToList();

            // when
            await Task.WhenAll(reportingVehicles);

            VehicleLocationUpdate actualVehicleLocationUpdate =
                await this.terraMapClient.VehicleLocationClient.RetrieveVehicleLocationsAsync(
                    new VehicleLocationRequest(),
                    cancellationToken);

            // then
            actualVehicleLocationUpdate.VehicleLocations.OrderBy(vehicleLocation => vehicleLocation.VehicleId)
                .Should().BeEquivalentTo(
                    expectedVehicleLocations.OrderBy(vehicleLocation => vehicleLocation.VehicleId),
                    options => options.WithStrictOrdering());
        }
    }
}
