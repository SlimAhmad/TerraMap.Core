// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Clients.VehicleLocations.Exceptions;
using TerraMap.Core.Models.Configurations;
using TerraMap.Core.Models.Services.Foundations.VehicleLocations.Exceptions;

namespace TerraMap.Providers.LocationFeed.Tests.Acceptance.Clients.VehicleLocations
{
    public sealed partial class VehicleLocationClientTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfNoProviderIsRegisteredAsync()
        {
            // given
            await using var emptyTerraMapClient = new TerraMapClient(new TerraMapConfiguration());

            // when
            ValueTask<VehicleLocationUpdate> retrieveVehicleLocationsTask =
                emptyTerraMapClient.VehicleLocationClient.RetrieveVehicleLocationsAsync(
                    new VehicleLocationRequest(),
                    TestContext.Current.CancellationToken);

            VehicleLocationClientValidationException actualException =
                await Assert.ThrowsAsync<VehicleLocationClientValidationException>(
                    retrieveVehicleLocationsTask.AsTask);

            // then
            actualException.InnerException.Should().BeOfType<NotSupportedVehicleLocationException>();
        }

        [Fact]
        public async Task ShouldStopWaitingForVehiclesIfCancellationIsRequestedAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            var vehicleLocationRequest = new VehicleLocationRequest();
            vehicleLocationRequest.ChangedAfterVersion = 0;

            // when
            ValueTask<VehicleLocationUpdate> retrieveVehicleLocationsTask =
                this.terraMapClient.VehicleLocationClient.RetrieveVehicleLocationsAsync(
                    vehicleLocationRequest,
                    cancellationTokenSource.Token);

            await cancellationTokenSource.CancelAsync();

            // then
            await Assert.ThrowsAnyAsync<OperationCanceledException>(retrieveVehicleLocationsTask.AsTask);
        }
    }
}
