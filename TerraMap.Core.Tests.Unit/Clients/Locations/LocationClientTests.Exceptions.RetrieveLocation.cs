// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Locations;
using TerraMap.Core.Models.Clients.Locations.Exceptions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.Locations
{
    public partial class LocationClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfValidationErrorOccursAsync(
            Xeption validationException)
        {
            // given
            LocationRequest someLocationRequest = new Filler<LocationRequest>().WithDates().Create();
            var innerException = validationException.InnerException as Xeption;

            var expectedLocationClientValidationException =
                new LocationClientValidationException(
                    message: "Location client validation error occurred, fix the errors and try again.",
                    innerException: innerException,
                    data: innerException.Data);

            this.locationProcessingServiceMock.Setup(service =>
                service.RetrieveLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask<Location> retrieveLocationTask =
                this.locationClient.RetrieveLocationAsync(
                    someLocationRequest,
                    TestContext.Current.CancellationToken);

            LocationClientValidationException actualLocationClientValidationException =
                await Assert.ThrowsAsync<LocationClientValidationException>(
                    retrieveLocationTask.AsTask);

            // then
            actualLocationClientValidationException.Should().BeEquivalentTo(
                expectedLocationClientValidationException);

            this.locationProcessingServiceMock.Verify(service =>
                service.RetrieveLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.locationProcessingServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfDependencyErrorOccursAsync(
            Xeption dependencyException)
        {
            // given
            LocationRequest someLocationRequest = new Filler<LocationRequest>().WithDates().Create();
            var innerException = dependencyException.InnerException as Xeption;

            var expectedLocationClientDependencyException =
                new LocationClientDependencyException(
                    message: "Location client dependency error occurred, contact support.",
                    innerException: innerException,
                    data: innerException.Data);

            this.locationProcessingServiceMock.Setup(service =>
                service.RetrieveLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<Location> retrieveLocationTask =
                this.locationClient.RetrieveLocationAsync(
                    someLocationRequest,
                    TestContext.Current.CancellationToken);

            LocationClientDependencyException actualLocationClientDependencyException =
                await Assert.ThrowsAsync<LocationClientDependencyException>(
                    retrieveLocationTask.AsTask);

            // then
            actualLocationClientDependencyException.Should().BeEquivalentTo(
                expectedLocationClientDependencyException);

            this.locationProcessingServiceMock.Verify(service =>
                service.RetrieveLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.locationProcessingServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAsync()
        {
            // given
            LocationRequest someLocationRequest = new Filler<LocationRequest>().WithDates().Create();
            var serviceException = new Exception(GetRandomString());
            var innerException = new Xeption(serviceException.Message, serviceException);

            var expectedLocationClientServiceException =
                new LocationClientServiceException(
                    message: "Location client service error occurred, contact support.",
                    innerException: innerException,
                    data: serviceException.Data);

            this.locationProcessingServiceMock.Setup(service =>
                service.RetrieveLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Location> retrieveLocationTask =
                this.locationClient.RetrieveLocationAsync(
                    someLocationRequest,
                    TestContext.Current.CancellationToken);

            LocationClientServiceException actualLocationClientServiceException =
                await Assert.ThrowsAsync<LocationClientServiceException>(
                    retrieveLocationTask.AsTask);

            // then
            actualLocationClientServiceException.Should().BeEquivalentTo(
                expectedLocationClientServiceException);

            this.locationProcessingServiceMock.Verify(service =>
                service.RetrieveLocationAsync(someLocationRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.locationProcessingServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawOnRetrieveAsync()
        {
            // given
            LocationRequest someLocationRequest = new Filler<LocationRequest>().WithDates().Create();
            var cancelledToken = new CancellationToken(canceled: true);
            var operationCanceledException = new OperationCanceledException(cancelledToken);

            this.locationProcessingServiceMock.Setup(service =>
                service.RetrieveLocationAsync(someLocationRequest, cancelledToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Location> retrieveLocationTask =
                this.locationClient.RetrieveLocationAsync(someLocationRequest, cancelledToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveLocationTask.AsTask);

            // then
            actualException.Should().BeSameAs(operationCanceledException);
        }
    }
}
