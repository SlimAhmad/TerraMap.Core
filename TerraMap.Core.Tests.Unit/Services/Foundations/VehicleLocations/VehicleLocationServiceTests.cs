// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using System.Threading;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Brokers.VehicleLocations;
using TerraMap.Core.Services.Foundations.VehicleLocations;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.VehicleLocations
{
    public partial class VehicleLocationServiceTests
    {
        private readonly Mock<IVehicleLocationBroker> vehicleLocationBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IVehicleLocationService vehicleLocationService;

        public VehicleLocationServiceTests()
        {
            this.vehicleLocationBrokerMock = new Mock<IVehicleLocationBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.vehicleLocationService = new VehicleLocationService(
                vehicleLocationBroker: this.vehicleLocationBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Exception> ProviderFailures()
        {
            return new TheoryData<Exception>
            {
                new FakeVehicleLocationProviderDependencyException(GetRandomString()),
                new FakeVehicleLocationProviderServiceException(GetRandomString())
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static int GetRandomNumber() =>
            new IntRange(min: 2, max: 10).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static VehicleLocationRequest CreateRandomVehicleLocationRequest() =>
            new VehicleLocationRequest { ChangedAfterVersion = GetRandomNumber() };

        private static LocationCapabilities CreateLocationCapabilities() =>
            new LocationCapabilities { IsHeadingSupported = true, IsSpeedSupported = true };

        private static VehicleLocationUpdate CreateRandomVehicleLocationUpdate()
        {
            return new VehicleLocationUpdate
            {
                Version = GetRandomNumber(),

                VehicleLocations =
                [
                    new VehicleLocation
                    {
                        VehicleId = GetRandomString(),

                        Location = new Location
                        {
                            Coordinate = new Coordinate { Latitude = 6.5, Longitude = 3.4 },
                            RecordedAt = DateTimeOffset.UtcNow
                        }
                    }
                ],

                RemovedVehicleIds = [GetRandomString()]
            };
        }

        private void SetupCapabilities(LocationCapabilities locationCapabilities)
        {
            this.vehicleLocationBrokerMock.Setup(broker =>
                broker.GetVehicleLocationCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(locationCapabilities);
        }

        private void VerifyCapabilitiesCall()
        {
            this.vehicleLocationBrokerMock.Verify(broker =>
                broker.GetVehicleLocationCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        private void VerifyNoOtherCalls()
        {
            this.vehicleLocationBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
