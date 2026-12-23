// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.PlaceSuggestions;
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
            ShouldThrowDependencyValidationExceptionOnRetrievePlaceIfValidationErrorOccursAndLogItAsync(
                Xeption dependencyValidationException)
        {
            // given
            PlaceSuggestion somePlaceSuggestion = CreateRandomPlaceSuggestion();

            var expectedPlaceOrchestrationDependencyValidationException =
                new PlaceOrchestrationDependencyValidationException(
                    message: "Place orchestration dependency validation error occurred, fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.placeSuggestionServiceMock.Setup(service =>
                service.RetrievePlaceAsync(somePlaceSuggestion, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<Place> retrievePlaceTask =
                this.placeOrchestrationService.RetrievePlaceAsync(
                    somePlaceSuggestion,
                    TestContext.Current.CancellationToken);

            PlaceOrchestrationDependencyValidationException actualPlaceOrchestrationDependencyValidationException =
                await Assert.ThrowsAsync<PlaceOrchestrationDependencyValidationException>(
                    retrievePlaceTask.AsTask);

            // then
            actualPlaceOrchestrationDependencyValidationException.Should().BeEquivalentTo(
                expectedPlaceOrchestrationDependencyValidationException);

            this.placeSuggestionServiceMock.Verify(service =>
                service.RetrievePlaceAsync(somePlaceSuggestion, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceOrchestrationDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrievePlaceIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            PlaceSuggestion somePlaceSuggestion = CreateRandomPlaceSuggestion();

            var expectedPlaceOrchestrationDependencyException =
                new PlaceOrchestrationDependencyException(
                    message: "Place orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.placeSuggestionServiceMock.Setup(service =>
                service.RetrievePlaceAsync(somePlaceSuggestion, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<Place> retrievePlaceTask =
                this.placeOrchestrationService.RetrievePlaceAsync(
                    somePlaceSuggestion,
                    TestContext.Current.CancellationToken);

            PlaceOrchestrationDependencyException actualPlaceOrchestrationDependencyException =
                await Assert.ThrowsAsync<PlaceOrchestrationDependencyException>(
                    retrievePlaceTask.AsTask);

            // then
            actualPlaceOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedPlaceOrchestrationDependencyException);

            this.placeSuggestionServiceMock.Verify(service =>
                service.RetrievePlaceAsync(somePlaceSuggestion, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrievePlaceIfTimeoutOccursAndLogItAsync()
        {
            // given
            PlaceSuggestion somePlaceSuggestion = CreateRandomPlaceSuggestion();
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

            this.placeSuggestionServiceMock.Setup(service =>
                service.RetrievePlaceAsync(somePlaceSuggestion, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Place> retrievePlaceTask =
                this.placeOrchestrationService.RetrievePlaceAsync(
                    somePlaceSuggestion,
                    TestContext.Current.CancellationToken);

            PlaceOrchestrationDependencyException actualPlaceOrchestrationDependencyException =
                await Assert.ThrowsAsync<PlaceOrchestrationDependencyException>(
                    retrievePlaceTask.AsTask);

            // then
            actualPlaceOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedPlaceOrchestrationDependencyException);

            this.placeSuggestionServiceMock.Verify(service =>
                service.RetrievePlaceAsync(somePlaceSuggestion, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrievePlaceAsync()
        {
            // given
            PlaceSuggestion somePlaceSuggestion = CreateRandomPlaceSuggestion();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<Place> retrievePlaceTask =
                this.placeOrchestrationService.RetrievePlaceAsync(
                    somePlaceSuggestion,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrievePlaceTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrievePlaceIfServiceErrorOccursAndLogItAsync()
        {
            // given
            PlaceSuggestion somePlaceSuggestion = CreateRandomPlaceSuggestion();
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

            this.placeSuggestionServiceMock.Setup(service =>
                service.RetrievePlaceAsync(somePlaceSuggestion, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Place> retrievePlaceTask =
                this.placeOrchestrationService.RetrievePlaceAsync(
                    somePlaceSuggestion,
                    TestContext.Current.CancellationToken);

            PlaceOrchestrationServiceException actualPlaceOrchestrationServiceException =
                await Assert.ThrowsAsync<PlaceOrchestrationServiceException>(
                    retrievePlaceTask.AsTask);

            // then
            actualPlaceOrchestrationServiceException.Should().BeEquivalentTo(
                expectedPlaceOrchestrationServiceException);

            this.placeSuggestionServiceMock.Verify(service =>
                service.RetrievePlaceAsync(somePlaceSuggestion, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceOrchestrationServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
