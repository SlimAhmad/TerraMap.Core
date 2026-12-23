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
using TerraMap.Core.Models.Services.Foundations.GeofencePresences.Exceptions;
using TerraMap.Core.Models.Services.Processings.GeofenceAlerts.Exceptions;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Processings.GeofenceAlerts
{
    public partial class GeofenceAlertProcessingServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRemoveIfValidationErrorOccursAndLogItAsync()
        {
            // given
            string someVehicleId = GetRandomString();
            var innerException = new Xeption(GetRandomString());

            var geofencePresenceValidationException =
                new GeofencePresenceValidationException(GetRandomString(), innerException);

            var expectedGeofenceAlertProcessingDependencyValidationException =
                new GeofenceAlertProcessingDependencyValidationException(
                    message: "Geofence alert processing dependency validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: innerException);

            this.geofencePresenceServiceMock.Setup(service =>
                service.RemoveGeofencePresenceByVehicleIdAsync(someVehicleId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(geofencePresenceValidationException);

            // when
            ValueTask<List<string>> removeTask =
                this.geofenceAlertProcessingService.RemoveVehicleByIdAsync(
                    someVehicleId,
                    TestContext.Current.CancellationToken);

            GeofenceAlertProcessingDependencyValidationException actualException =
                await Assert.ThrowsAsync<GeofenceAlertProcessingDependencyValidationException>(removeTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedGeofenceAlertProcessingDependencyValidationException);

            this.geofencePresenceServiceMock.Verify(service =>
                service.RemoveGeofencePresenceByVehicleIdAsync(someVehicleId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedGeofenceAlertProcessingDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRemoveIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            string someVehicleId = GetRandomString();

            var expectedGeofenceAlertProcessingDependencyException =
                new GeofenceAlertProcessingDependencyException(
                    message: "Geofence alert processing dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.geofencePresenceServiceMock.Setup(service =>
                service.RemoveGeofencePresenceByVehicleIdAsync(someVehicleId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<string>> removeTask =
                this.geofenceAlertProcessingService.RemoveVehicleByIdAsync(
                    someVehicleId,
                    TestContext.Current.CancellationToken);

            GeofenceAlertProcessingDependencyException actualException =
                await Assert.ThrowsAsync<GeofenceAlertProcessingDependencyException>(removeTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedGeofenceAlertProcessingDependencyException);

            this.geofencePresenceServiceMock.Verify(service =>
                service.RemoveGeofencePresenceByVehicleIdAsync(someVehicleId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedGeofenceAlertProcessingDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRemoveIfTimeoutOccursAndLogItAsync()
        {
            // given
            string someVehicleId = GetRandomString();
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
                service.RemoveGeofencePresenceByVehicleIdAsync(someVehicleId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<string>> removeTask =
                this.geofenceAlertProcessingService.RemoveVehicleByIdAsync(
                    someVehicleId,
                    TestContext.Current.CancellationToken);

            GeofenceAlertProcessingDependencyException actualException =
                await Assert.ThrowsAsync<GeofenceAlertProcessingDependencyException>(removeTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedGeofenceAlertProcessingDependencyException);

            this.geofencePresenceServiceMock.Verify(service =>
                service.RemoveGeofencePresenceByVehicleIdAsync(someVehicleId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedGeofenceAlertProcessingDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRemoveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            string someVehicleId = GetRandomString();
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
                service.RemoveGeofencePresenceByVehicleIdAsync(someVehicleId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<string>> removeTask =
                this.geofenceAlertProcessingService.RemoveVehicleByIdAsync(
                    someVehicleId,
                    TestContext.Current.CancellationToken);

            GeofenceAlertProcessingServiceException actualException =
                await Assert.ThrowsAsync<GeofenceAlertProcessingServiceException>(removeTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedGeofenceAlertProcessingServiceException);

            this.geofencePresenceServiceMock.Verify(service =>
                service.RemoveGeofencePresenceByVehicleIdAsync(someVehicleId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedGeofenceAlertProcessingServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
