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
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task ShouldThrowValidationExceptionOnRemoveIfVehicleIdIsInvalidAndLogItAsync(
            string invalidVehicleId)
        {
            // given
            var invalidVehicleLocationFeedException =
                new InvalidVehicleLocationFeedException(
                    message: "Vehicle location is invalid, fix the errors and try again.");

            invalidVehicleLocationFeedException.AddData(key: "vehicleId", values: "Text is required");

            var expectedVehicleLocationFeedValidationException =
                new VehicleLocationFeedValidationException(
                    message: "Vehicle location feed validation error occurred, fix the errors and try again.",
                    innerException: invalidVehicleLocationFeedException);

            // when
            ValueTask<VehicleLocation> removeVehicleLocationTask =
                this.vehicleLocationFeedService.RemoveVehicleLocationByIdAsync(
                    invalidVehicleId,
                    TestContext.Current.CancellationToken);

            VehicleLocationFeedValidationException actualVehicleLocationFeedValidationException =
                await Assert.ThrowsAsync<VehicleLocationFeedValidationException>(
                    removeVehicleLocationTask.AsTask);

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
