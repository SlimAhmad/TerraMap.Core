// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Providers.LocationFeed.Models.Brokers.LocationFeeds;
using TerraMap.Providers.LocationFeed.Models.Services.Foundations.LocationFeeds.Exceptions;

namespace TerraMap.Providers.LocationFeed.Tests.Unit.Services.Foundations.LocationFeeds
{
    public partial class LocationFeedServiceTests
    {
        public static TheoryData<Location, string, string> InvalidLocations()
        {
            const string coordinateMessage =
                "A latitude from -90 to 90 and a longitude from -180 to 180 are required";

            Location noCoordinateLocation = CreateLocation(DateTimeOffset.UtcNow);
            noCoordinateLocation.Coordinate = null;
            Location northLocation = CreateLocation(DateTimeOffset.UtcNow);
            northLocation.Coordinate.Latitude = 90.1;
            Location westLocation = CreateLocation(DateTimeOffset.UtcNow);
            westLocation.Coordinate.Longitude = -180.1;
            Location unknownLocation = CreateLocation(DateTimeOffset.UtcNow);
            unknownLocation.Coordinate.Latitude = double.NaN;

            return new TheoryData<Location, string, string>
            {
                { noCoordinateLocation, nameof(Location.Coordinate), coordinateMessage },
                { northLocation, nameof(Location.Coordinate), coordinateMessage },
                { westLocation, nameof(Location.Coordinate), coordinateMessage },
                { unknownLocation, nameof(Location.Coordinate), coordinateMessage },
                { CreateLocation(default), nameof(Location.RecordedAt), "Date is required" }
            };
        }

        [Theory]
        [MemberData(nameof(InvalidLocations))]
        public async Task ShouldThrowValidationExceptionOnAddIfLocationIsInvalidAndLogItAsync(
            Location invalidLocation,
            string parameter,
            string message)
        {
            // given

            var invalidLocationFeedException =
                new InvalidLocationFeedException(
                    message: "Location is invalid, fix the errors and try again.");

            invalidLocationFeedException.AddData(
                key: parameter,
                values: message);

            var expectedLocationFeedValidationException =
                new LocationFeedValidationException(
                    message: "Location feed validation error occurred, fix the errors and try again.",
                    innerException: invalidLocationFeedException);

            // when
            ValueTask<Location> addLocationTask =
                this.locationFeedService.AddLocationAsync(
                    invalidLocation,
                    TestContext.Current.CancellationToken);

            LocationFeedValidationException actualLocationFeedValidationException =
                await Assert.ThrowsAsync<LocationFeedValidationException>(
                    addLocationTask.AsTask);

            // then
            actualLocationFeedValidationException.Should().BeEquivalentTo(
                expectedLocationFeedValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedLocationFeedValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfLocationIsNullAndLogItAsync()
        {
            // given
            Location nullLocation = null;

            var nullLocationFeedException =
                new NullLocationFeedException(
                    message: "Location is null.");

            var expectedLocationFeedValidationException =
                new LocationFeedValidationException(
                    message: "Location feed validation error occurred, fix the errors and try again.",
                    innerException: nullLocationFeedException);

            // when
            ValueTask<Location> addLocationTask =
                this.locationFeedService.AddLocationAsync(
                    nullLocation,
                    TestContext.Current.CancellationToken);

            LocationFeedValidationException actualLocationFeedValidationException =
                await Assert.ThrowsAsync<LocationFeedValidationException>(
                    addLocationTask.AsTask);

            // then
            actualLocationFeedValidationException.Should().BeEquivalentTo(
                expectedLocationFeedValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedLocationFeedValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
