// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq.Expressions;
using System.Threading;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Providers.LocationFeed.Brokers.Loggings;
using TerraMap.Providers.LocationFeed.Brokers.VehicleLocationFeeds;
using TerraMap.Providers.LocationFeed.Models.Brokers.VehicleLocationFeeds;
using TerraMap.Providers.LocationFeed.Services.Foundations.VehicleLocationFeeds;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.LocationFeed.Tests.Unit.Services.Foundations.VehicleLocationFeeds
{
    public partial class VehicleLocationFeedServiceTests
    {
        private readonly Mock<IVehicleLocationFeedBroker> vehicleLocationFeedBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IVehicleLocationFeedService vehicleLocationFeedService;

        public VehicleLocationFeedServiceTests()
        {
            this.vehicleLocationFeedBrokerMock = new Mock<IVehicleLocationFeedBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.vehicleLocationFeedService = new VehicleLocationFeedService(
                vehicleLocationFeedBroker: this.vehicleLocationFeedBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static int GetRandomNumber() =>
            new IntRange(min: 2, max: 10).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static VehicleLocation CreateVehicleLocation(string vehicleId, DateTimeOffset recordedAt)
        {
            return new VehicleLocation
            {
                VehicleId = vehicleId,

                Location = new Location
                {
                    Coordinate = new Coordinate { Latitude = 6.5, Longitude = 3.4 },
                    RecordedAt = recordedAt
                }
            };
        }

        private static VehicleLocationState CreateState(params VehicleLocation[] vehicleLocations)
        {
            long version = GetRandomNumber();

            return new VehicleLocationState
            {
                Version = version,

                Entries = vehicleLocations.ToImmutableDictionary(
                    vehicleLocation => vehicleLocation.VehicleId,
                    vehicleLocation => new VehicleLocationEntry
                    {
                        Version = version,
                        VehicleLocation = vehicleLocation
                    })
            };
        }

        private void SetupState(VehicleLocationState vehicleLocationState)
        {
            this.vehicleLocationFeedBrokerMock.Setup(broker =>
                broker.SelectStateAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(vehicleLocationState);
        }

        private void VerifyStateSelected(Times times)
        {
            this.vehicleLocationFeedBrokerMock.Verify(broker =>
                broker.SelectStateAsync(It.IsAny<CancellationToken>()),
                    times);
        }

        private void VerifyNoOtherCalls()
        {
            this.vehicleLocationFeedBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
