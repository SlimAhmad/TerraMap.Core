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
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Core.Models.Services.Foundations.GeofencePresences.Exceptions;
using TerraMap.Core.Models.Services.Processings.GeofenceAlerts.Exceptions;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Processings.GeofenceAlerts
{
    public partial class GeofenceAlertProcessingServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnTrackIfValidationErrorOccursAndLogItAsync()
        {
            // given
            VehicleLocation someVehicleLocation = CreateRandomVehicleLocation();

            GeofenceAlertRequest someGeofenceAlertRequest =
                CreateGeofenceAlertRequest(someVehicleLocation, CreateAreaGeofence());

            var innerException = new Xeption(GetRandomString());

            var geofencePresenceValidationException =
                new GeofencePresenceValidationException(GetRandomString(), innerException);

            var expectedGeofenceAlertProcessingDependencyValidationException =
                new GeofenceAlertProcessingDependencyValidationException(
                    message: "Geofence alert processing dependency validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: innerException);

            this.geofencePresenceServiceMock.Setup(service =>
                service.RetrieveGeofencePresenceByVehicleIdAsync(
                    someVehicleLocation.VehicleId,
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(geofencePresenceValidationException);

            // when
            ValueTask<List<GeofenceAlert>> trackTask =
                this.geofenceAlertProcessingService.TrackVehicleLocationsAsync(
                    someGeofenceAlertRequest,
                    TestContext.Current.CancellationToken);

            GeofenceAlertProcessingDependencyValidationException actualException =
                await Assert.ThrowsAsync<GeofenceAlertProcessingDependencyValidationException>(trackTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedGeofenceAlertProcessingDependencyValidationException);

            this.geofencePresenceServiceMock.Verify(service =>
                service.RetrieveGeofencePresenceByVehicleIdAsync(
                    someVehicleLocation.VehicleId,
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedGeofenceAlertProcessingDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnTrackIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            VehicleLocation someVehicleLocation = CreateRandomVehicleLocation();

            GeofenceAlertRequest someGeofenceAlertRequest =
                CreateGeofenceAlertRequest(someVehicleLocation, CreateAreaGeofence());

            var expectedGeofenceAlertProcessingDependencyException =
                new GeofenceAlertProcessingDependencyException(
                    message: "Geofence alert processing dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.geofencePresenceServiceMock.Setup(service =>
                service.RetrieveGeofencePresenceByVehicleIdAsync(
                    someVehicleLocation.VehicleId,
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<GeofenceAlert>> trackTask =
                this.geofenceAlertProcessingService.TrackVehicleLocationsAsync(
                    someGeofenceAlertRequest,
                    TestContext.Current.CancellationToken);

            GeofenceAlertProcessingDependencyException actualException =
                await Assert.ThrowsAsync<GeofenceAlertProcessingDependencyException>(trackTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedGeofenceAlertProcessingDependencyException);

            this.geofencePresenceServiceMock.Verify(service =>
                service.RetrieveGeofencePresenceByVehicleIdAsync(
                    someVehicleLocation.VehicleId,
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedGeofenceAlertProcessingDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnTrackIfTimeoutOccursAndLogItAsync()
        {
            // given
            VehicleLocation someVehicleLocation = CreateRandomVehicleLocation();

            GeofenceAlertRequest someGeofenceAlertRequest =
                CreateGeofenceAlertRequest(someVehicleLocation, CreateAreaGeofence());

            var operationCanceledException = new OperationCanceledException();
            var timeoutException = new TimeoutException("The dependency operation timed out.");

            var timeoutGeofenceAlertProcessingException =
                new TimeoutGeofenceAlertProcessingException(
                    message: "Failed geofence alert processing timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedGeofenceAlertProcessingDependencyException =
                new GeofenceAlertProcessingDependencyException(
                    message: "Geofence alert processing dependency error occurred, contact support.",
                    innerException: timeoutGeofenceAlertProcessingException);

            this.geofencePresenceServiceMock.Setup(service =>
                service.RetrieveGeofencePresenceByVehicleIdAsync(
                    someVehicleLocation.VehicleId,
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<GeofenceAlert>> trackTask =
                this.geofenceAlertProcessingService.TrackVehicleLocationsAsync(
                    someGeofenceAlertRequest,
                    TestContext.Current.CancellationToken);

            GeofenceAlertProcessingDependencyException actualException =
                await Assert.ThrowsAsync<GeofenceAlertProcessingDependencyException>(trackTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedGeofenceAlertProcessingDependencyException);

            this.geofencePresenceServiceMock.Verify(service =>
                service.RetrieveGeofencePresenceByVehicleIdAsync(
                    someVehicleLocation.VehicleId,
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedGeofenceAlertProcessingDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnTrackIfServiceErrorOccursAndLogItAsync()
        {
            // given
            VehicleLocation someVehicleLocation = CreateRandomVehicleLocation();

            GeofenceAlertRequest someGeofenceAlertRequest =
                CreateGeofenceAlertRequest(someVehicleLocation, CreateAreaGeofence());

            var serviceException = new Exception(GetRandomString());

            var failedGeofenceAlertProcessingServiceException =
                new FailedGeofenceAlertProcessingServiceException(
                    message: "Failed geofence alert processing service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedGeofenceAlertProcessingServiceException =
                new GeofenceAlertProcessingServiceException(
                    message: "Geofence alert processing service error occurred, contact support.",
                    innerException: failedGeofenceAlertProcessingServiceException);

            this.geofencePresenceServiceMock.Setup(service =>
                service.RetrieveGeofencePresenceByVehicleIdAsync(
                    someVehicleLocation.VehicleId,
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<GeofenceAlert>> trackTask =
                this.geofenceAlertProcessingService.TrackVehicleLocationsAsync(
                    someGeofenceAlertRequest,
                    TestContext.Current.CancellationToken);

            GeofenceAlertProcessingServiceException actualException =
                await Assert.ThrowsAsync<GeofenceAlertProcessingServiceException>(trackTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedGeofenceAlertProcessingServiceException);

            this.geofencePresenceServiceMock.Verify(service =>
                service.RetrieveGeofencePresenceByVehicleIdAsync(
                    someVehicleLocation.VehicleId,
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedGeofenceAlertProcessingServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnTrackAsync()
        {
            // given
            VehicleLocation someVehicleLocation = CreateRandomVehicleLocation();
            SetupGeofencePresence(someVehicleLocation.VehicleId, geofencePresence: null);

            GeofenceAlertRequest someGeofenceAlertRequest =
                CreateGeofenceAlertRequest(someVehicleLocation, CreateAreaGeofence());

            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<List<GeofenceAlert>> trackTask =
                this.geofenceAlertProcessingService.TrackVehicleLocationsAsync(
                    someGeofenceAlertRequest,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(trackTask.AsTask);
            VerifyNoOtherCalls();
        }
    }
}
