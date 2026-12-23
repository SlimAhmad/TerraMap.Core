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
        public async Task ShouldThrowValidationExceptionOnRetrieveByLocationIfValidationErrorOccursAsync(
            Xeption validationException)
        {
            // given
            List<Geofence> someGeofences = [new Filler<Geofence>().Create()];
            LocationRequest someLocationRequest = new Filler<LocationRequest>().WithDates().Create();
            var innerException = validationException.InnerException as Xeption;

            var expectedGeofenceClientValidationException =
                new GeofenceClientValidationException(
                    message: "Geofence client validation error occurred, fix the errors and try again.",
                    innerException: innerException,
                    data: innerException.Data);

            this.geofenceProcessingServiceMock.Setup(service =>
                service.RetrieveGeofencesByLocationAsync(
                    someGeofences,
                    someLocationRequest,
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask<List<Geofence>> retrieveGeofencesByLocationTask =
                this.geofenceClient.RetrieveGeofencesByLocationAsync(
                    someGeofences, someLocationRequest,
                    TestContext.Current.CancellationToken);

            GeofenceClientValidationException actualGeofenceClientValidationException =
                await Assert.ThrowsAsync<GeofenceClientValidationException>(
                    retrieveGeofencesByLocationTask.AsTask);

            // then
            actualGeofenceClientValidationException.Should().BeEquivalentTo(
                expectedGeofenceClientValidationException);

            this.geofenceProcessingServiceMock.Verify(service =>
                service.RetrieveGeofencesByLocationAsync(
                    someGeofences,
                    someLocationRequest,
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.geofenceProcessingServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveByLocationIfDependencyErrorOccursAsync(
            Xeption dependencyException)
        {
            // given
            List<Geofence> someGeofences = [new Filler<Geofence>().Create()];
            LocationRequest someLocationRequest = new Filler<LocationRequest>().WithDates().Create();
            var innerException = dependencyException.InnerException as Xeption;

            var expectedGeofenceClientDependencyException =
                new GeofenceClientDependencyException(
                    message: "Geofence client dependency error occurred, contact support.",
                    innerException: innerException,
                    data: innerException.Data);

            this.geofenceProcessingServiceMock.Setup(service =>
                service.RetrieveGeofencesByLocationAsync(
                    someGeofences,
                    someLocationRequest,
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<Geofence>> retrieveGeofencesByLocationTask =
                this.geofenceClient.RetrieveGeofencesByLocationAsync(
                    someGeofences, someLocationRequest,
                    TestContext.Current.CancellationToken);

            GeofenceClientDependencyException actualGeofenceClientDependencyException =
                await Assert.ThrowsAsync<GeofenceClientDependencyException>(
                    retrieveGeofencesByLocationTask.AsTask);

            // then
            actualGeofenceClientDependencyException.Should().BeEquivalentTo(
                expectedGeofenceClientDependencyException);

            this.geofenceProcessingServiceMock.Verify(service =>
                service.RetrieveGeofencesByLocationAsync(
                    someGeofences,
                    someLocationRequest,
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.geofenceProcessingServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveByLocationIfServiceErrorOccursAsync()
        {
            // given
            List<Geofence> someGeofences = [new Filler<Geofence>().Create()];
            LocationRequest someLocationRequest = new Filler<LocationRequest>().WithDates().Create();
            var serviceException = new Exception(GetRandomString());
            var innerException = new Xeption(serviceException.Message, serviceException);

            var expectedGeofenceClientServiceException =
                new GeofenceClientServiceException(
                    message: "Geofence client service error occurred, contact support.",
                    innerException: innerException,
                    data: serviceException.Data);

            this.geofenceProcessingServiceMock.Setup(service =>
                service.RetrieveGeofencesByLocationAsync(
                    someGeofences,
                    someLocationRequest,
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<Geofence>> retrieveGeofencesByLocationTask =
                this.geofenceClient.RetrieveGeofencesByLocationAsync(
                    someGeofences, someLocationRequest,
                    TestContext.Current.CancellationToken);

            GeofenceClientServiceException actualGeofenceClientServiceException =
                await Assert.ThrowsAsync<GeofenceClientServiceException>(
                    retrieveGeofencesByLocationTask.AsTask);

            // then
            actualGeofenceClientServiceException.Should().BeEquivalentTo(
                expectedGeofenceClientServiceException);

            this.geofenceProcessingServiceMock.Verify(service =>
                service.RetrieveGeofencesByLocationAsync(
                    someGeofences,
                    someLocationRequest,
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.geofenceProcessingServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawOnRetrieveByLocationAsync()
        {
            // given
            List<Geofence> someGeofences = [new Filler<Geofence>().Create()];
            LocationRequest someLocationRequest = new Filler<LocationRequest>().WithDates().Create();
            var cancelledToken = new CancellationToken(canceled: true);
            var operationCanceledException = new OperationCanceledException(cancelledToken);

            this.geofenceProcessingServiceMock.Setup(service =>
                service.RetrieveGeofencesByLocationAsync(someGeofences, someLocationRequest, cancelledToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<Geofence>> retrieveGeofencesByLocationTask =
                this.geofenceClient.RetrieveGeofencesByLocationAsync(
                    someGeofences,
                    someLocationRequest,
                    cancelledToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveGeofencesByLocationTask.AsTask);

            // then
            actualException.Should().BeSameAs(operationCanceledException);
        }
    }
}
