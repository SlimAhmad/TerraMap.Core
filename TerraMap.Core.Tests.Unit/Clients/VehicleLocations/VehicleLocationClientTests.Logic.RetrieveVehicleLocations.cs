// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.VehicleLocations;
using Tynamix.ObjectFiller;

namespace TerraMap.Core.Tests.Unit.Clients.VehicleLocations
{
    public partial class VehicleLocationClientTests
    {
        [Fact]
        public async Task ShouldRetrieveVehicleLocationsAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            VehicleLocationRequest inputVehicleLocationRequest = CreateRandomVehicleLocationRequest();
            VehicleLocationUpdate returnedValue = new Filler<VehicleLocationUpdate>().WithDates().Create();
            VehicleLocationUpdate expectedValue = returnedValue.DeepClone();

            this.vehicleLocationServiceMock.Setup(service =>
                service.RetrieveVehicleLocationsAsync(inputVehicleLocationRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            VehicleLocationUpdate actualValue =
                await this.vehicleLocationClient.RetrieveVehicleLocationsAsync(
                    inputVehicleLocationRequest,
                    cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.vehicleLocationServiceMock.Verify(service =>
                service.RetrieveVehicleLocationsAsync(inputVehicleLocationRequest, cancellationToken),
                    Times.Once);

            this.vehicleLocationServiceMock.VerifyNoOtherCalls();
        }
    }
}
