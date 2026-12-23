// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Abstractions.VehicleLocations.Exceptions;
using TerraMap.Providers.LocationFeed.Models.Configurations;
using TerraMap.Providers.LocationFeed.Models.Services.Foundations.VehicleLocationFeeds.Exceptions;
using TerraMap.Providers.LocationFeed.Services.Foundations.VehicleLocationFeeds;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.LocationFeed.Tests.Unit
{
    public class VehicleLocationFeedProviderTests
    {
        private readonly Mock<IVehicleLocationFeedService> vehicleLocationFeedServiceMock;
        private readonly VehicleLocationFeedProvider vehicleLocationFeedProvider;

        public VehicleLocationFeedProviderTests()
        {
            this.vehicleLocationFeedServiceMock = new Mock<IVehicleLocationFeedService>();
            this.vehicleLocationFeedProvider = new VehicleLocationFeedProvider(this.vehicleLocationFeedServiceMock.Object);
        }

        [Fact]
        public async Task ShouldAddVehicleLocationsAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            List<VehicleLocation> inputValue = [CreateVehicleLocation()];
            List<VehicleLocation> returnedValue = [CreateVehicleLocation()];
            List<VehicleLocation> expectedValue = returnedValue.DeepClone();

            this.vehicleLocationFeedServiceMock.Setup(service =>
                service.AddVehicleLocationsAsync(inputValue, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            List<VehicleLocation> actualValue =
                await this.vehicleLocationFeedProvider.AddVehicleLocationsAsync(inputValue, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.vehicleLocationFeedServiceMock.Verify(service =>
                service.AddVehicleLocationsAsync(inputValue, cancellationToken),
                    Times.Once);

            this.vehicleLocationFeedServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRemoveVehicleLocationByIdAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            string inputValue = GetRandomString();
            VehicleLocation returnedValue = CreateVehicleLocation();
            VehicleLocation expectedValue = returnedValue.DeepClone();

            this.vehicleLocationFeedServiceMock.Setup(service =>
                service.RemoveVehicleLocationByIdAsync(inputValue, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            VehicleLocation actualValue =
                await this.vehicleLocationFeedProvider.RemoveVehicleLocationByIdAsync(inputValue, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.vehicleLocationFeedServiceMock.Verify(service =>
                service.RemoveVehicleLocationByIdAsync(inputValue, cancellationToken),
                    Times.Once);

            this.vehicleLocationFeedServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldGetVehicleLocationsAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            var inputValue = new VehicleLocationRequest();
            VehicleLocationUpdate returnedValue = CreateVehicleLocationUpdate();
            VehicleLocationUpdate expectedValue = returnedValue.DeepClone();

            this.vehicleLocationFeedServiceMock.Setup(service =>
                service.RetrieveVehicleLocationsAsync(inputValue, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            VehicleLocationUpdate actualValue =
                await this.vehicleLocationFeedProvider.GetVehicleLocationsAsync(inputValue, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.vehicleLocationFeedServiceMock.Verify(service =>
                service.RetrieveVehicleLocationsAsync(inputValue, cancellationToken),
                    Times.Once);

            this.vehicleLocationFeedServiceMock.VerifyNoOtherCalls();
        }

        private static VehicleLocationUpdate CreateVehicleLocationUpdate()
        {
            return new VehicleLocationUpdate
            {
                Version = 7,
                VehicleLocations = [CreateVehicleLocation()],
                RemovedVehicleIds = [GetRandomString()]
            };
        }

        private static VehicleLocation CreateVehicleLocation()
        {
            return new VehicleLocation
            {
                VehicleId = GetRandomString(),

                Location = new Location
                {
                    Coordinate = new Coordinate { Latitude = 6.5, Longitude = 3.4 },
                    RecordedAt = DateTimeOffset.UtcNow
                }
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}
