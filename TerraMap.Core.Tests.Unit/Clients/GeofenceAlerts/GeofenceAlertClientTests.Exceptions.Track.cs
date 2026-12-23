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
using TerraMap.Core.Models.Clients.GeofenceAlerts.Exceptions;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.GeofenceAlerts
{
    public partial class GeofenceAlertClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowValidationExceptionOnTrackIfValidationErrorOccursAsync(Xeption validationException)
        {
            // given
            GeofenceAlertRequest someGeofenceAlertRequest = CreateRandomGeofenceAlertRequest();
            var innerException = validationException.InnerException as Xeption;

            var expectedGeofenceAlertClientValidationException =
                new GeofenceAlertClientValidationException(
                    message: "Geofence alert client validation error occurred, fix the errors and try again.",
                    innerException: innerException,
                    data: innerException.Data);

            this.geofenceAlertProcessingServiceMock.Setup(service =>
                service.TrackVehicleLocationsAsync(someGeofenceAlertRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask<List<GeofenceAlert>> trackTask = this.geofenceAlertClient.TrackVehicleLocationsAsync(
                someGeofenceAlertRequest,
                TestContext.Current.CancellationToken);

            GeofenceAlertClientValidationException actualException =
                await Assert.ThrowsAsync<GeofenceAlertClientValidationException>(trackTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedGeofenceAlertClientValidationException);

            this.geofenceAlertProcessingServiceMock.Verify(service =>
                service.TrackVehicleLocationsAsync(someGeofenceAlertRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.geofenceAlertProcessingServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnTrackIfDependencyErrorOccursAsync(Xeption dependencyException)
        {
            // given
            GeofenceAlertRequest someGeofenceAlertRequest = CreateRandomGeofenceAlertRequest();
            var innerException = dependencyException.InnerException as Xeption;

            var expectedGeofenceAlertClientDependencyException =
                new GeofenceAlertClientDependencyException(
                    message: "Geofence alert client dependency error occurred, contact support.",
                    innerException: innerException,
                    data: innerException.Data);

            this.geofenceAlertProcessingServiceMock.Setup(service =>
                service.TrackVehicleLocationsAsync(someGeofenceAlertRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<GeofenceAlert>> trackTask = this.geofenceAlertClient.TrackVehicleLocationsAsync(
                someGeofenceAlertRequest,
                TestContext.Current.CancellationToken);

            GeofenceAlertClientDependencyException actualException =
                await Assert.ThrowsAsync<GeofenceAlertClientDependencyException>(trackTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedGeofenceAlertClientDependencyException);

            this.geofenceAlertProcessingServiceMock.Verify(service =>
                service.TrackVehicleLocationsAsync(someGeofenceAlertRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.geofenceAlertProcessingServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnTrackIfServiceErrorOccursAsync()
        {
            // given
            GeofenceAlertRequest someGeofenceAlertRequest = CreateRandomGeofenceAlertRequest();
            var serviceException = new Exception(GetRandomString());
            var innerException = new Xeption(serviceException.Message, serviceException);

            var expectedGeofenceAlertClientServiceException =
                new GeofenceAlertClientServiceException(
                    message: "Geofence alert client service error occurred, contact support.",
                    innerException: innerException,
                    data: innerException.Data);

            this.geofenceAlertProcessingServiceMock.Setup(service =>
                service.TrackVehicleLocationsAsync(someGeofenceAlertRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<GeofenceAlert>> trackTask = this.geofenceAlertClient.TrackVehicleLocationsAsync(
                someGeofenceAlertRequest,
                TestContext.Current.CancellationToken);

            GeofenceAlertClientServiceException actualException =
                await Assert.ThrowsAsync<GeofenceAlertClientServiceException>(trackTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedGeofenceAlertClientServiceException);

            this.geofenceAlertProcessingServiceMock.Verify(service =>
                service.TrackVehicleLocationsAsync(someGeofenceAlertRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.geofenceAlertProcessingServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawOnTrackAsync()
        {
            // given
            GeofenceAlertRequest someGeofenceAlertRequest = CreateRandomGeofenceAlertRequest();
            var cancelledToken = new CancellationToken(canceled: true);
            var operationCanceledException = new OperationCanceledException(cancelledToken);

            this.geofenceAlertProcessingServiceMock.Setup(service =>
                service.TrackVehicleLocationsAsync(someGeofenceAlertRequest, cancelledToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<GeofenceAlert>> trackTask =
                this.geofenceAlertClient.TrackVehicleLocationsAsync(someGeofenceAlertRequest, cancelledToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(trackTask.AsTask);

            // then
            actualException.Should().BeSameAs(operationCanceledException);
        }
    }
}
