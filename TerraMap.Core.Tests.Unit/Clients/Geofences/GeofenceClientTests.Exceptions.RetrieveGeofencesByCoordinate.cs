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
using TerraMap.Core.Models.Clients.Geofences.Exceptions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.Geofences
{
    public partial class GeofenceClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowValidationExceptionOnRetrieveByCoordinateIfValidationErrorOccursAsync(
            Xeption validationException)
        {
            // given
            List<Geofence> someGeofences = [new Filler<Geofence>().Create()];
            Coordinate someCoordinate = new Filler<Coordinate>().Create();
            var innerException = validationException.InnerException as Xeption;

            var expectedGeofenceClientValidationException =
                new GeofenceClientValidationException(
                    message: "Geofence client validation error occurred, fix the errors and try again.",
                    innerException: innerException,
                    data: innerException.Data);

            this.geofenceProcessingServiceMock.Setup(service =>
                service.RetrieveGeofencesByCoordinateAsync(
                    someGeofences,
                    someCoordinate,
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask<List<Geofence>> retrieveGeofencesByCoordinateTask =
                this.geofenceClient.RetrieveGeofencesByCoordinateAsync(
                    someGeofences, someCoordinate,
                    TestContext.Current.CancellationToken);

            GeofenceClientValidationException actualGeofenceClientValidationException =
                await Assert.ThrowsAsync<GeofenceClientValidationException>(
                    retrieveGeofencesByCoordinateTask.AsTask);

            // then
            actualGeofenceClientValidationException.Should().BeEquivalentTo(
                expectedGeofenceClientValidationException);

            this.geofenceProcessingServiceMock.Verify(service =>
                service.RetrieveGeofencesByCoordinateAsync(
                    someGeofences,
                    someCoordinate,
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.geofenceProcessingServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveByCoordinateIfDependencyErrorOccursAsync(
            Xeption dependencyException)
        {
            // given
            List<Geofence> someGeofences = [new Filler<Geofence>().Create()];
            Coordinate someCoordinate = new Filler<Coordinate>().Create();
            var innerException = dependencyException.InnerException as Xeption;

            var expectedGeofenceClientDependencyException =
                new GeofenceClientDependencyException(
                    message: "Geofence client dependency error occurred, contact support.",
                    innerException: innerException,
                    data: innerException.Data);

            this.geofenceProcessingServiceMock.Setup(service =>
                service.RetrieveGeofencesByCoordinateAsync(
                    someGeofences,
                    someCoordinate,
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<Geofence>> retrieveGeofencesByCoordinateTask =
                this.geofenceClient.RetrieveGeofencesByCoordinateAsync(
                    someGeofences, someCoordinate,
                    TestContext.Current.CancellationToken);

            GeofenceClientDependencyException actualGeofenceClientDependencyException =
                await Assert.ThrowsAsync<GeofenceClientDependencyException>(
                    retrieveGeofencesByCoordinateTask.AsTask);

            // then
            actualGeofenceClientDependencyException.Should().BeEquivalentTo(
                expectedGeofenceClientDependencyException);

            this.geofenceProcessingServiceMock.Verify(service =>
                service.RetrieveGeofencesByCoordinateAsync(
                    someGeofences,
                    someCoordinate,
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.geofenceProcessingServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveByCoordinateIfServiceErrorOccursAsync()
        {
            // given
            List<Geofence> someGeofences = [new Filler<Geofence>().Create()];
            Coordinate someCoordinate = new Filler<Coordinate>().Create();
            var serviceException = new Exception(GetRandomString());
            var innerException = new Xeption(serviceException.Message, serviceException);

            var expectedGeofenceClientServiceException =
                new GeofenceClientServiceException(
                    message: "Geofence client service error occurred, contact support.",
                    innerException: innerException,
                    data: serviceException.Data);

            this.geofenceProcessingServiceMock.Setup(service =>
                service.RetrieveGeofencesByCoordinateAsync(
                    someGeofences,
                    someCoordinate,
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<Geofence>> retrieveGeofencesByCoordinateTask =
                this.geofenceClient.RetrieveGeofencesByCoordinateAsync(
                    someGeofences, someCoordinate,
                    TestContext.Current.CancellationToken);

            GeofenceClientServiceException actualGeofenceClientServiceException =
                await Assert.ThrowsAsync<GeofenceClientServiceException>(
                    retrieveGeofencesByCoordinateTask.AsTask);

            // then
            actualGeofenceClientServiceException.Should().BeEquivalentTo(
                expectedGeofenceClientServiceException);

            this.geofenceProcessingServiceMock.Verify(service =>
                service.RetrieveGeofencesByCoordinateAsync(
                    someGeofences,
                    someCoordinate,
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.geofenceProcessingServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawOnRetrieveByCoordinateAsync()
        {
            // given
            List<Geofence> someGeofences = [new Filler<Geofence>().Create()];
            Coordinate someCoordinate = new Filler<Coordinate>().Create();
            var cancelledToken = new CancellationToken(canceled: true);
            var operationCanceledException = new OperationCanceledException(cancelledToken);

            this.geofenceProcessingServiceMock.Setup(service =>
                service.RetrieveGeofencesByCoordinateAsync(someGeofences, someCoordinate, cancelledToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<Geofence>> retrieveGeofencesByCoordinateTask =
                this.geofenceClient.RetrieveGeofencesByCoordinateAsync(someGeofences, someCoordinate, cancelledToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveGeofencesByCoordinateTask.AsTask);

            // then
            actualException.Should().BeSameAs(operationCanceledException);
        }
    }
}
