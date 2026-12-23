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

            this.vehicleLocationFeedProvider =
                new VehicleLocationFeedProvider(this.vehicleLocationFeedServiceMock.Object);
        }

        public static TheoryData<Xeption, Type> ServiceExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption, Type>
            {
                {
                    new VehicleLocationFeedValidationException(GetRandomString(), innerException),
                    typeof(IVehicleLocationProviderValidationException)
                },
                {
                    new VehicleLocationFeedDependencyException(GetRandomString(), innerException),
                    typeof(IVehicleLocationProviderDependencyException)
                },
                {
                    new VehicleLocationFeedServiceException(GetRandomString(), innerException),
                    typeof(IVehicleLocationProviderServiceException)
                }
            };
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

        [Theory]
        [MemberData(nameof(ServiceExceptions))]
        public async Task ShouldThrowProviderExceptionOnAddIfServiceFailsAsync(
            Xeption serviceException,
            Type expectedExceptionType)
        {
            // given
            List<VehicleLocation> someValue = [CreateVehicleLocation()];

            this.vehicleLocationFeedServiceMock.Setup(service =>
                service.AddVehicleLocationsAsync(someValue, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<VehicleLocation>> providerTask =
                this.vehicleLocationFeedProvider.AddVehicleLocationsAsync(
                    someValue,
                    TestContext.Current.CancellationToken);

            Xeption actualException =
                await Assert.ThrowsAnyAsync<Xeption>(providerTask.AsTask);

            // then
            actualException.Should().BeAssignableTo(expectedExceptionType);
            actualException.InnerException.Should().BeSameAs(serviceException.InnerException);
            actualException.Data.Should().BeEquivalentTo(serviceException.InnerException.Data);
        }

        [Theory]
        [MemberData(nameof(ServiceExceptions))]
        public async Task ShouldThrowProviderExceptionOnRemoveIfServiceFailsAsync(
            Xeption serviceException,
            Type expectedExceptionType)
        {
            // given
            string someValue = GetRandomString();

            this.vehicleLocationFeedServiceMock.Setup(service =>
                service.RemoveVehicleLocationByIdAsync(someValue, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<VehicleLocation> providerTask =
                this.vehicleLocationFeedProvider.RemoveVehicleLocationByIdAsync(
                    someValue,
                    TestContext.Current.CancellationToken);

            Xeption actualException =
                await Assert.ThrowsAnyAsync<Xeption>(providerTask.AsTask);

            // then
            actualException.Should().BeAssignableTo(expectedExceptionType);
            actualException.InnerException.Should().BeSameAs(serviceException.InnerException);
            actualException.Data.Should().BeEquivalentTo(serviceException.InnerException.Data);
        }

        [Theory]
        [MemberData(nameof(ServiceExceptions))]
        public async Task ShouldThrowProviderExceptionOnGetIfServiceFailsAsync(
            Xeption serviceException,
            Type expectedExceptionType)
        {
            // given
            var someValue = new VehicleLocationRequest();

            this.vehicleLocationFeedServiceMock.Setup(service =>
                service.RetrieveVehicleLocationsAsync(someValue, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<VehicleLocationUpdate> providerTask =
                this.vehicleLocationFeedProvider.GetVehicleLocationsAsync(
                    someValue,
                    TestContext.Current.CancellationToken);

            Xeption actualException =
                await Assert.ThrowsAnyAsync<Xeption>(providerTask.AsTask);

            // then
            actualException.Should().BeAssignableTo(expectedExceptionType);
            actualException.InnerException.Should().BeSameAs(serviceException.InnerException);
            actualException.Data.Should().BeEquivalentTo(serviceException.InnerException.Data);
        }

        [Fact]
        public void ShouldDescribeWhatTheFeedSupports()
        {
            // given
            var vehicleLocationFeedConfiguration = new VehicleLocationFeedConfiguration();

            var expectedLocationCapabilities = new LocationCapabilities
            {
                IsHeadingSupported = true,
                IsSpeedSupported = true
            };

            // when
            var vehicleLocationFeedProvider = new VehicleLocationFeedProvider(vehicleLocationFeedConfiguration);

            // then
            vehicleLocationFeedProvider.Name.Should().Be("VehicleLocationFeed");
            vehicleLocationFeedProvider.Capabilities.Should().BeEquivalentTo(expectedLocationCapabilities);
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
