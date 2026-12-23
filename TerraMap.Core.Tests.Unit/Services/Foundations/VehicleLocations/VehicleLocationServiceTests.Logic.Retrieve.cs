// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.VehicleLocations;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.VehicleLocations
{
    public partial class VehicleLocationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveVehicleLocationsAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            VehicleLocationRequest inputVehicleLocationRequest = CreateRandomVehicleLocationRequest();
            VehicleLocationUpdate randomVehicleLocationUpdate = CreateRandomVehicleLocationUpdate();
            VehicleLocationUpdate retrievedVehicleLocationUpdate = randomVehicleLocationUpdate;
            VehicleLocationUpdate expectedVehicleLocationUpdate = retrievedVehicleLocationUpdate.DeepClone();
            SetupCapabilities(CreateLocationCapabilities());

            this.vehicleLocationBrokerMock.Setup(broker =>
                broker.GetVehicleLocationsAsync(inputVehicleLocationRequest, cancellationToken))
                    .ReturnsAsync(retrievedVehicleLocationUpdate);

            // when
            VehicleLocationUpdate actualVehicleLocationUpdate =
                await this.vehicleLocationService.RetrieveVehicleLocationsAsync(
                    inputVehicleLocationRequest,
                    cancellationToken);

            // then
            actualVehicleLocationUpdate.Should().BeEquivalentTo(expectedVehicleLocationUpdate);
            VerifyCapabilitiesCall();

            this.vehicleLocationBrokerMock.Verify(broker =>
                broker.GetVehicleLocationsAsync(inputVehicleLocationRequest, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
