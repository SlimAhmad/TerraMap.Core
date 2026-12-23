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
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Places;
using TerraMap.Core.Models.Services.Orchestrations.Places.Exceptions;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Orchestrations.Places
{
    public partial class PlaceOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task
            ShouldThrowDependencyValidationExceptionOnRetrieveAddressesIfValidationErrorOccursAndLogItAsync(
                Xeption dependencyValidationException)
        {
            // given
            AddressRequest someAddressRequest = CreateRandomAddressRequest();

            var expectedPlaceOrchestrationDependencyValidationException =
                new PlaceOrchestrationDependencyValidationException(
                    message: "Place orchestration dependency validation error occurred, fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.addressServiceMock.Setup(service =>
                service.RetrieveAddressesAsync(someAddressRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.placeOrchestrationService.RetrieveAddressesAsync(
                    someAddressRequest,
                    TestContext.Current.CancellationToken);

            PlaceOrchestrationDependencyValidationException actualPlaceOrchestrationDependencyValidationException =
                await Assert.ThrowsAsync<PlaceOrchestrationDependencyValidationException>(
                    retrieveAddressesTask.AsTask);

            // then
            actualPlaceOrchestrationDependencyValidationException.Should().BeEquivalentTo(
                expectedPlaceOrchestrationDependencyValidationException);

            this.addressServiceMock.Verify(service =>
                service.RetrieveAddressesAsync(someAddressRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceOrchestrationDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveAddressesIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            AddressRequest someAddressRequest = CreateRandomAddressRequest();

            var expectedPlaceOrchestrationDependencyException =
                new PlaceOrchestrationDependencyException(
                    message: "Place orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.addressServiceMock.Setup(service =>
                service.RetrieveAddressesAsync(someAddressRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.placeOrchestrationService.RetrieveAddressesAsync(
                    someAddressRequest,
                    TestContext.Current.CancellationToken);

            PlaceOrchestrationDependencyException actualPlaceOrchestrationDependencyException =
                await Assert.ThrowsAsync<PlaceOrchestrationDependencyException>(
                    retrieveAddressesTask.AsTask);

            // then
            actualPlaceOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedPlaceOrchestrationDependencyException);

            this.addressServiceMock.Verify(service =>
                service.RetrieveAddressesAsync(someAddressRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveAddressesIfTimeoutOccursAndLogItAsync()
        {
            // given
            AddressRequest someAddressRequest = CreateRandomAddressRequest();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutPlaceOrchestrationException =
                new TimeoutPlaceOrchestrationException(
                    message: "Failed place orchestration timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedPlaceOrchestrationDependencyException =
                new PlaceOrchestrationDependencyException(
                    message: "Place orchestration dependency error occurred, contact support.",
                    innerException: timeoutPlaceOrchestrationException);

            this.addressServiceMock.Setup(service =>
                service.RetrieveAddressesAsync(someAddressRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.placeOrchestrationService.RetrieveAddressesAsync(
                    someAddressRequest,
                    TestContext.Current.CancellationToken);

            PlaceOrchestrationDependencyException actualPlaceOrchestrationDependencyException =
                await Assert.ThrowsAsync<PlaceOrchestrationDependencyException>(
                    retrieveAddressesTask.AsTask);

            // then
            actualPlaceOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedPlaceOrchestrationDependencyException);

            this.addressServiceMock.Verify(service =>
                service.RetrieveAddressesAsync(someAddressRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAddressesAsync()
        {
            // given
            AddressRequest someAddressRequest = CreateRandomAddressRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.placeOrchestrationService.RetrieveAddressesAsync(
                    someAddressRequest,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveAddressesTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveAddressesIfServiceErrorOccursAndLogItAsync()
        {
            // given
            AddressRequest someAddressRequest = CreateRandomAddressRequest();
            var serviceException = new Exception(GetRandomString());

            var failedPlaceOrchestrationServiceException =
                new FailedPlaceOrchestrationServiceException(
                    message: "Failed place orchestration service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedPlaceOrchestrationServiceException =
                new PlaceOrchestrationServiceException(
                    message: "Place orchestration service error occurred, contact support.",
                    innerException: failedPlaceOrchestrationServiceException);

            this.addressServiceMock.Setup(service =>
                service.RetrieveAddressesAsync(someAddressRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<Address>> retrieveAddressesTask =
                this.placeOrchestrationService.RetrieveAddressesAsync(
                    someAddressRequest,
                    TestContext.Current.CancellationToken);

            PlaceOrchestrationServiceException actualPlaceOrchestrationServiceException =
                await Assert.ThrowsAsync<PlaceOrchestrationServiceException>(
                    retrieveAddressesTask.AsTask);

            // then
            actualPlaceOrchestrationServiceException.Should().BeEquivalentTo(
                expectedPlaceOrchestrationServiceException);

            this.addressServiceMock.Verify(service =>
                service.RetrieveAddressesAsync(someAddressRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceOrchestrationServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
