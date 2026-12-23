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
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfLocationRequestIsNullAndLogItAsync()
        {
            // given
            LocationRequest nullLocationRequest = null;

            var nullLocationFeedRequestException =
                new NullLocationFeedRequestException(
                    message: "Location request is null.");

            var expectedLocationFeedValidationException =
                new LocationFeedValidationException(
                    message: "Location feed validation error occurred, fix the errors and try again.",
                    innerException: nullLocationFeedRequestException);

            // when
            ValueTask<Location> retrieveLocationTask =
                this.locationFeedService.RetrieveLocationAsync(
                    nullLocationRequest,
                    TestContext.Current.CancellationToken);

            LocationFeedValidationException actualLocationFeedValidationException =
                await Assert.ThrowsAsync<LocationFeedValidationException>(
                    retrieveLocationTask.AsTask);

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
