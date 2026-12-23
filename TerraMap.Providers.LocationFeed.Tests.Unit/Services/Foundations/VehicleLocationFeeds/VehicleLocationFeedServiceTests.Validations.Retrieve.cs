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
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Providers.LocationFeed.Models.Brokers.VehicleLocationFeeds;
using TerraMap.Providers.LocationFeed.Models.Services.Foundations.VehicleLocationFeeds.Exceptions;

namespace TerraMap.Providers.LocationFeed.Tests.Unit.Services.Foundations.VehicleLocationFeeds
{
    public partial class VehicleLocationFeedServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfVehicleLocationRequestIsNullAndLogItAsync()
        {
            // given
            VehicleLocationRequest nullVehicleLocationRequest = null;

            var nullVehicleLocationFeedRequestException =
                new NullVehicleLocationFeedRequestException(
                    message: "Vehicle location request is null.");

            var expectedVehicleLocationFeedValidationException =
                new VehicleLocationFeedValidationException(
                    message: "Vehicle location feed validation error occurred, fix the errors and try again.",
                    innerException: nullVehicleLocationFeedRequestException);

            // when
            ValueTask<VehicleLocationUpdate> retrieveVehicleLocationsTask =
                this.vehicleLocationFeedService.RetrieveVehicleLocationsAsync(
                    nullVehicleLocationRequest,
                    TestContext.Current.CancellationToken);

            VehicleLocationFeedValidationException actualVehicleLocationFeedValidationException =
                await Assert.ThrowsAsync<VehicleLocationFeedValidationException>(
                    retrieveVehicleLocationsTask.AsTask);

            // then
            actualVehicleLocationFeedValidationException.Should().BeEquivalentTo(
                expectedVehicleLocationFeedValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedVehicleLocationFeedValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
