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
using TerraMap.Providers.LocationFeed.Models.Configurations;
using TerraMap.Providers.LocationFeed.Services.Foundations.LocationFeeds;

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
    }
}
