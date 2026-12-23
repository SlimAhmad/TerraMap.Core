// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.Locations.Exceptions;
using TerraMap.Providers.LocationFeed.Models.Configurations;
using TerraMap.Providers.LocationFeed.Models.Services.Foundations.LocationFeeds.Exceptions;
using TerraMap.Providers.LocationFeed.Services.Foundations.LocationFeeds;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.LocationFeed.Tests.Unit
{
    public class LocationFeedProviderTests
    {
        private readonly Mock<ILocationFeedService> locationFeedServiceMock;
        private readonly LocationFeedProvider locationFeedProvider;

        public LocationFeedProviderTests()
        {
            this.locationFeedServiceMock = new Mock<ILocationFeedService>();
            this.locationFeedProvider = new LocationFeedProvider(this.locationFeedServiceMock.Object);
        }

        public static TheoryData<Xeption, Type> ServiceExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption, Type>
            {
                {
                    new LocationFeedValidationException(GetRandomString(), innerException),
                    typeof(ILocationProviderValidationException)
                },
                {
                    new LocationFeedDependencyException(GetRandomString(), innerException),
                    typeof(ILocationProviderDependencyException)
                },
                {
                    new LocationFeedServiceException(GetRandomString(), innerException),
                    typeof(ILocationProviderServiceException)
                }
            };
        }

        [Fact]
        public async Task ShouldAddLocationAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Location inputLocation = CreateLocation();
            Location returnedLocation = CreateLocation();
            Location expectedLocation = returnedLocation.DeepClone();

            this.locationFeedServiceMock.Setup(service =>
                service.AddLocationAsync(inputLocation, cancellationToken))
                    .ReturnsAsync(returnedLocation);

            // when
            Location actualLocation =
                await this.locationFeedProvider.AddLocationAsync(inputLocation, cancellationToken);

            // then
            actualLocation.Should().BeEquivalentTo(expectedLocation);

            this.locationFeedServiceMock.Verify(service =>
                service.AddLocationAsync(inputLocation, cancellationToken),
                    Times.Once);

            this.locationFeedServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldGetLocationAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            LocationRequest inputLocationRequest = new LocationRequest();
            Location returnedLocation = CreateLocation();
            Location expectedLocation = returnedLocation.DeepClone();

            this.locationFeedServiceMock.Setup(service =>
                service.RetrieveLocationAsync(inputLocationRequest, cancellationToken))
                    .ReturnsAsync(returnedLocation);

            // when
            Location actualLocation =
                await this.locationFeedProvider.GetLocationAsync(inputLocationRequest, cancellationToken);

            // then
            actualLocation.Should().BeEquivalentTo(expectedLocation);

            this.locationFeedServiceMock.Verify(service =>
                service.RetrieveLocationAsync(inputLocationRequest, cancellationToken),
                    Times.Once);

            this.locationFeedServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ServiceExceptions))]
        public async Task ShouldThrowProviderExceptionOnAddIfServiceFailsAsync(
            Xeption serviceException,
            Type expectedExceptionType)
        {
            // given
            Location someLocation = CreateLocation();

            this.locationFeedServiceMock.Setup(service =>
                service.AddLocationAsync(someLocation, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Location> addLocationTask =
                this.locationFeedProvider.AddLocationAsync(someLocation, TestContext.Current.CancellationToken);

            Xeption actualException =
                await Assert.ThrowsAnyAsync<Xeption>(addLocationTask.AsTask);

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
            LocationRequest someLocationRequest = new LocationRequest();

            this.locationFeedServiceMock.Setup(service =>
                service.RetrieveLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Location> getLocationTask =
                this.locationFeedProvider.GetLocationAsync(someLocationRequest, TestContext.Current.CancellationToken);

            Xeption actualException =
                await Assert.ThrowsAnyAsync<Xeption>(getLocationTask.AsTask);

            // then
            actualException.Should().BeAssignableTo(expectedExceptionType);
            actualException.InnerException.Should().BeSameAs(serviceException.InnerException);
            actualException.Data.Should().BeEquivalentTo(serviceException.InnerException.Data);
        }

        [Fact]
        public void ShouldDescribeWhatTheFeedSupports()
        {
            // given
            var locationFeedConfiguration = new LocationFeedConfiguration();

            var expectedLocationCapabilities = new LocationCapabilities
            {
                IsHeadingSupported = true,
                IsSpeedSupported = true
            };

            // when
            var locationFeedProvider = new LocationFeedProvider(locationFeedConfiguration);

            // then
            locationFeedProvider.Name.Should().Be("LocationFeed");
            locationFeedProvider.Capabilities.Should().BeEquivalentTo(expectedLocationCapabilities);
        }

        private static Location CreateLocation()
        {
            return new Location
            {
                Coordinate = new Coordinate { Latitude = 6.5, Longitude = 3.4 },
                RecordedAt = DateTimeOffset.UtcNow
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}
