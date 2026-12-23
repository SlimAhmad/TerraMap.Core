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
using TerraMap.Abstractions.Geofences;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Core.Models.Services.Processings.Geofences.Exceptions;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Processings.Geofences
{
    public partial class GeofenceProcessingServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task
            ShouldThrowDependencyValidationExceptionOnRetrieveByLocationIfValidationErrorOccursAndLogItAsync(
                Xeption dependencyValidationException)
        {
            // given
            List<Geofence> someGeofences = CreateRandomGeofences();
            LocationRequest someLocationRequest = CreateRandomLocationRequest();

            var expectedGeofenceProcessingDependencyValidationException =
                new GeofenceProcessingDependencyValidationException(
                    message: "Geofence processing dependency validation error occurred, fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.locationServiceMock.Setup(service =>
                service.RetrieveLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<List<Geofence>> retrieveGeofencesByLocationTask =
                this.geofenceProcessingService.RetrieveGeofencesByLocationAsync(
                    someGeofences,
                    someLocationRequest,
                    TestContext.Current.CancellationToken);

            GeofenceProcessingDependencyValidationException actualGeofenceProcessingDependencyValidationException =
                await Assert.ThrowsAsync<GeofenceProcessingDependencyValidationException>(
                    retrieveGeofencesByLocationTask.AsTask);

            // then
            actualGeofenceProcessingDependencyValidationException.Should().BeEquivalentTo(
                expectedGeofenceProcessingDependencyValidationException);

            this.locationServiceMock.Verify(service =>
                service.RetrieveLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedGeofenceProcessingDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveByLocationIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            List<Geofence> someGeofences = CreateRandomGeofences();
            LocationRequest someLocationRequest = CreateRandomLocationRequest();

            var expectedGeofenceProcessingDependencyException =
                new GeofenceProcessingDependencyException(
                    message: "Geofence processing dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.locationServiceMock.Setup(service =>
                service.RetrieveLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<Geofence>> retrieveGeofencesByLocationTask =
                this.geofenceProcessingService.RetrieveGeofencesByLocationAsync(
                    someGeofences,
                    someLocationRequest,
                    TestContext.Current.CancellationToken);

            GeofenceProcessingDependencyException actualGeofenceProcessingDependencyException =
                await Assert.ThrowsAsync<GeofenceProcessingDependencyException>(
                    retrieveGeofencesByLocationTask.AsTask);

            // then
            actualGeofenceProcessingDependencyException.Should().BeEquivalentTo(
                expectedGeofenceProcessingDependencyException);

            this.locationServiceMock.Verify(service =>
                service.RetrieveLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedGeofenceProcessingDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveByLocationIfTimeoutOccursAndLogItAsync()
        {
            // given
            List<Geofence> someGeofences = CreateRandomGeofences();
            LocationRequest someLocationRequest = CreateRandomLocationRequest();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutGeofenceProcessingException =
                new TimeoutGeofenceProcessingException(
                    message: "Failed geofence processing timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedGeofenceProcessingDependencyException =
                new GeofenceProcessingDependencyException(
                    message: "Geofence processing dependency error occurred, contact support.",
                    innerException: timeoutGeofenceProcessingException);

            this.locationServiceMock.Setup(service =>
                service.RetrieveLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<Geofence>> retrieveGeofencesByLocationTask =
                this.geofenceProcessingService.RetrieveGeofencesByLocationAsync(
                    someGeofences,
                    someLocationRequest,
                    TestContext.Current.CancellationToken);

            GeofenceProcessingDependencyException actualGeofenceProcessingDependencyException =
                await Assert.ThrowsAsync<GeofenceProcessingDependencyException>(
                    retrieveGeofencesByLocationTask.AsTask);

            // then
            actualGeofenceProcessingDependencyException.Should().BeEquivalentTo(
                expectedGeofenceProcessingDependencyException);

            this.locationServiceMock.Verify(service =>
                service.RetrieveLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedGeofenceProcessingDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveByLocationAsync()
        {
            // given
            List<Geofence> someGeofences = CreateRandomGeofences();
            LocationRequest someLocationRequest = CreateRandomLocationRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<List<Geofence>> retrieveGeofencesByLocationTask =
                this.geofenceProcessingService.RetrieveGeofencesByLocationAsync(
                    someGeofences,
                    someLocationRequest,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveGeofencesByLocationTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveByLocationIfServiceErrorOccursAndLogItAsync()
        {
            // given
            List<Geofence> someGeofences = CreateRandomGeofences();
            LocationRequest someLocationRequest = CreateRandomLocationRequest();
            var serviceException = new Exception(GetRandomString());

            var failedGeofenceProcessingServiceException =
                new FailedGeofenceProcessingServiceException(
                    message: "Failed geofence processing service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedGeofenceProcessingServiceException =
                new GeofenceProcessingServiceException(
                    message: "Geofence processing service error occurred, contact support.",
                    innerException: failedGeofenceProcessingServiceException);

            this.locationServiceMock.Setup(service =>
                service.RetrieveLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<Geofence>> retrieveGeofencesByLocationTask =
                this.geofenceProcessingService.RetrieveGeofencesByLocationAsync(
                    someGeofences,
                    someLocationRequest,
                    TestContext.Current.CancellationToken);

            GeofenceProcessingServiceException actualGeofenceProcessingServiceException =
                await Assert.ThrowsAsync<GeofenceProcessingServiceException>(
                    retrieveGeofencesByLocationTask.AsTask);

            // then
            actualGeofenceProcessingServiceException.Should().BeEquivalentTo(
                expectedGeofenceProcessingServiceException);

            this.locationServiceMock.Verify(service =>
                service.RetrieveLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedGeofenceProcessingServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
