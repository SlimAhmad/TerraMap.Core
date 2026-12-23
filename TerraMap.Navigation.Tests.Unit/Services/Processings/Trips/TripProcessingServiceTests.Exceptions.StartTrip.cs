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
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Models.Brokers.Geometries;
using TerraMap.Navigation.Models.Services.Foundations.Trips;
using TerraMap.Navigation.Models.Services.Processings.Trips.Exceptions;
using Xeptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Processings.Trips
{
    public partial class TripProcessingServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task ShouldThrowDependencyValidationExceptionOnStartIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            Trip someTrip = CreateRandomTrip();

            var expectedTripProcessingDependencyValidationException =
                new TripProcessingDependencyValidationException(
                    message: "Trip processing dependency validation error occurred, fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.tripServiceMock.Setup(service =>
                service.AddTripAsync(someTrip, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<Trip> startTripTask =
                this.tripProcessingService.StartTripAsync(
                    someTrip,
                    TestContext.Current.CancellationToken);

            TripProcessingDependencyValidationException actualTripProcessingDependencyValidationException =
                await Assert.ThrowsAsync<TripProcessingDependencyValidationException>(
                    startTripTask.AsTask);

            // then
            actualTripProcessingDependencyValidationException.Should().BeEquivalentTo(
                expectedTripProcessingDependencyValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.geometryBrokerMock.Verify(broker =>
                broker.GetLengthInMetersAsync(someTrip.Route.Path),
                    Times.Once);

            this.tripServiceMock.Verify(service =>
                service.AddTripAsync(someTrip, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripProcessingDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnStartIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            Trip someTrip = CreateRandomTrip();

            var expectedTripProcessingDependencyException =
                new TripProcessingDependencyException(
                    message: "Trip processing dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.tripServiceMock.Setup(service =>
                service.AddTripAsync(someTrip, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<Trip> startTripTask =
                this.tripProcessingService.StartTripAsync(
                    someTrip,
                    TestContext.Current.CancellationToken);

            TripProcessingDependencyException actualTripProcessingDependencyException =
                await Assert.ThrowsAsync<TripProcessingDependencyException>(
                    startTripTask.AsTask);

            // then
            actualTripProcessingDependencyException.Should().BeEquivalentTo(
                expectedTripProcessingDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.geometryBrokerMock.Verify(broker =>
                broker.GetLengthInMetersAsync(someTrip.Route.Path),
                    Times.Once);

            this.tripServiceMock.Verify(service =>
                service.AddTripAsync(someTrip, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripProcessingDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnStartIfTimeoutOccursAndLogItAsync()
        {
            // given
            Trip someTrip = CreateRandomTrip();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutTripProcessingException =
                new TimeoutTripProcessingException(
                    message: "Failed trip processing timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedTripProcessingDependencyException =
                new TripProcessingDependencyException(
                    message: "Trip processing dependency error occurred, contact support.",
                    innerException: timeoutTripProcessingException);

            this.tripServiceMock.Setup(service =>
                service.AddTripAsync(someTrip, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Trip> startTripTask =
                this.tripProcessingService.StartTripAsync(
                    someTrip,
                    TestContext.Current.CancellationToken);

            TripProcessingDependencyException actualTripProcessingDependencyException =
                await Assert.ThrowsAsync<TripProcessingDependencyException>(
                    startTripTask.AsTask);

            // then
            actualTripProcessingDependencyException.Should().BeEquivalentTo(
                expectedTripProcessingDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.geometryBrokerMock.Verify(broker =>
                broker.GetLengthInMetersAsync(someTrip.Route.Path),
                    Times.Once);

            this.tripServiceMock.Verify(service =>
                service.AddTripAsync(someTrip, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripProcessingDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnStartAsync()
        {
            // given
            Trip someTrip = CreateRandomTrip();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<Trip> startTripTask =
                this.tripProcessingService.StartTripAsync(
                    someTrip,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                startTripTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnStartIfServiceErrorOccursAndLogItAsync()
        {
            // given
            Trip someTrip = CreateRandomTrip();
            var serviceException = new Exception(GetRandomString());

            var failedTripProcessingServiceException =
                new FailedTripProcessingServiceException(
                    message: "Failed trip processing service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedTripProcessingServiceException =
                new TripProcessingServiceException(
                    message: "Trip processing service error occurred, contact support.",
                    innerException: failedTripProcessingServiceException);

            this.tripServiceMock.Setup(service =>
                service.AddTripAsync(someTrip, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Trip> startTripTask =
                this.tripProcessingService.StartTripAsync(
                    someTrip,
                    TestContext.Current.CancellationToken);

            TripProcessingServiceException actualTripProcessingServiceException =
                await Assert.ThrowsAsync<TripProcessingServiceException>(
                    startTripTask.AsTask);

            // then
            actualTripProcessingServiceException.Should().BeEquivalentTo(
                expectedTripProcessingServiceException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.geometryBrokerMock.Verify(broker =>
                broker.GetLengthInMetersAsync(someTrip.Route.Path),
                    Times.Once);

            this.tripServiceMock.Verify(service =>
                service.AddTripAsync(someTrip, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTripProcessingServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
