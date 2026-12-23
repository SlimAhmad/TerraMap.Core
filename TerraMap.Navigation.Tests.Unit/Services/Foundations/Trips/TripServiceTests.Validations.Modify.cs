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
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Models.Services.Foundations.Trips;
using TerraMap.Navigation.Models.Services.Foundations.Trips.Exceptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Foundations.Trips
{
    public partial class TripServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfTripIsInvalidAndLogItAsync()
        {
            // given
            var invalidTrip = new Trip();

            var invalidTripException =
                new InvalidTripException(
                    message: "Trip is invalid, fix the errors and try again.");

            invalidTripException.AddData(
                key: "Id",
                values: "Id is required");

            invalidTripException.AddData(
                key: "Route",
                values: "Route with a path of at least 2 coordinates is required");

            var expectedTripValidationException =
                new TripValidationException(
                    message: "Trip validation error occurred, fix the errors and try again.",
                    innerException: invalidTripException);

            // when
            ValueTask<Trip> modifyTripTask =
                this.tripService.ModifyTripAsync(
                    invalidTrip,
                    TestContext.Current.CancellationToken);

            TripValidationException actualTripValidationException =
                await Assert.ThrowsAsync<TripValidationException>(
                    modifyTripTask.AsTask);

            // then
            actualTripValidationException.Should().BeEquivalentTo(
                expectedTripValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfTripIsNullAndLogItAsync()
        {
            // given
            Trip nullTrip = null;

            var nullTripException =
                new NullTripException(
                    message: "Trip is null.");

            var expectedTripValidationException =
                new TripValidationException(
                    message: "Trip validation error occurred, fix the errors and try again.",
                    innerException: nullTripException);

            // when
            ValueTask<Trip> modifyTripTask =
                this.tripService.ModifyTripAsync(
                    nullTrip,
                    TestContext.Current.CancellationToken);

            TripValidationException actualTripValidationException =
                await Assert.ThrowsAsync<TripValidationException>(
                    modifyTripTask.AsTask);

            // then
            actualTripValidationException.Should().BeEquivalentTo(
                expectedTripValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
