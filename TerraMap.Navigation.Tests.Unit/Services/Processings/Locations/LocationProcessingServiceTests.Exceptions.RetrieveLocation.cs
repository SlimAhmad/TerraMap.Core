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
using TerraMap.Abstractions.Locations;
using TerraMap.Navigation.Models.Services.Processings.Locations.Exceptions;
using Xeptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Processings.Locations
{
    public partial class LocationProcessingServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            LocationRequest someLocationRequest = CreateRandomLocationRequest();

            var expectedLocationProcessingDependencyValidationException =
                new LocationProcessingDependencyValidationException(
                    message: "Location processing dependency validation error occurred, fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.locationServiceMock.Setup(service =>
                service.RetrieveLocationAsync(It.IsAny<LocationRequest>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<Location> retrieveLocationTask =
                this.locationProcessingService.RetrieveLocationAsync(
                    someLocationRequest,
                    TestContext.Current.CancellationToken);

            LocationProcessingDependencyValidationException actualLocationProcessingDependencyValidationException =
                await Assert.ThrowsAsync<LocationProcessingDependencyValidationException>(
                    retrieveLocationTask.AsTask);

            // then
            actualLocationProcessingDependencyValidationException.Should().BeEquivalentTo(
                expectedLocationProcessingDependencyValidationException);

            this.locationServiceMock.Verify(service =>
                service.RetrieveLocationAsync(It.IsAny<LocationRequest>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedLocationProcessingDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            LocationRequest someLocationRequest = CreateRandomLocationRequest();

            var expectedLocationProcessingDependencyException =
                new LocationProcessingDependencyException(
                    message: "Location processing dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.locationServiceMock.Setup(service =>
                service.RetrieveLocationAsync(It.IsAny<LocationRequest>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<Location> retrieveLocationTask =
                this.locationProcessingService.RetrieveLocationAsync(
                    someLocationRequest,
                    TestContext.Current.CancellationToken);

            LocationProcessingDependencyException actualLocationProcessingDependencyException =
                await Assert.ThrowsAsync<LocationProcessingDependencyException>(
                    retrieveLocationTask.AsTask);

            // then
            actualLocationProcessingDependencyException.Should().BeEquivalentTo(
                expectedLocationProcessingDependencyException);

            this.locationServiceMock.Verify(service =>
                service.RetrieveLocationAsync(It.IsAny<LocationRequest>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedLocationProcessingDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync()
        {
            // given
            LocationRequest someLocationRequest = CreateRandomLocationRequest();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutLocationProcessingException =
                new TimeoutLocationProcessingException(
                    message: "Failed location processing timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedLocationProcessingDependencyException =
                new LocationProcessingDependencyException(
                    message: "Location processing dependency error occurred, contact support.",
                    innerException: timeoutLocationProcessingException);

            this.locationServiceMock.Setup(service =>
                service.RetrieveLocationAsync(It.IsAny<LocationRequest>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Location> retrieveLocationTask =
                this.locationProcessingService.RetrieveLocationAsync(
                    someLocationRequest,
                    TestContext.Current.CancellationToken);

            LocationProcessingDependencyException actualLocationProcessingDependencyException =
                await Assert.ThrowsAsync<LocationProcessingDependencyException>(
                    retrieveLocationTask.AsTask);

            // then
            actualLocationProcessingDependencyException.Should().BeEquivalentTo(
                expectedLocationProcessingDependencyException);

            this.locationServiceMock.Verify(service =>
                service.RetrieveLocationAsync(It.IsAny<LocationRequest>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedLocationProcessingDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            LocationRequest someLocationRequest = CreateRandomLocationRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<Location> retrieveLocationTask =
                this.locationProcessingService.RetrieveLocationAsync(
                    someLocationRequest,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveLocationTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            LocationRequest someLocationRequest = CreateRandomLocationRequest();
            var serviceException = new Exception(GetRandomString());

            var failedLocationProcessingServiceException =
                new FailedLocationProcessingServiceException(
                    message: "Failed location processing service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedLocationProcessingServiceException =
                new LocationProcessingServiceException(
                    message: "Location processing service error occurred, contact support.",
                    innerException: failedLocationProcessingServiceException);

            this.locationServiceMock.Setup(service =>
                service.RetrieveLocationAsync(It.IsAny<LocationRequest>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Location> retrieveLocationTask =
                this.locationProcessingService.RetrieveLocationAsync(
                    someLocationRequest,
                    TestContext.Current.CancellationToken);

            LocationProcessingServiceException actualLocationProcessingServiceException =
                await Assert.ThrowsAsync<LocationProcessingServiceException>(
                    retrieveLocationTask.AsTask);

            // then
            actualLocationProcessingServiceException.Should().BeEquivalentTo(
                expectedLocationProcessingServiceException);

            this.locationServiceMock.Verify(service =>
                service.RetrieveLocationAsync(It.IsAny<LocationRequest>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedLocationProcessingServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
