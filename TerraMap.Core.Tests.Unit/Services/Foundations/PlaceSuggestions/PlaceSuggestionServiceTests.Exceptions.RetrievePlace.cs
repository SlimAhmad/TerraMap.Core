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
using TerraMap.Core.Models.Services.Foundations.PlaceSuggestions.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.PlaceSuggestions
{
    public partial class PlaceSuggestionServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrievePlaceIfProviderRejectsAndLogItAsync()
        {
            // given
            PlaceSuggestion somePlaceSuggestion = CreateRandomPlaceSuggestion();
            var providerException = new FakePlaceSuggestionProviderValidationException(GetRandomString());

            var rejectedPlaceSuggestionException =
                new RejectedPlaceSuggestionException(
                    message: "Place suggestion request was rejected by the provider, fix the errors and try again.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedPlaceSuggestionDependencyValidationException =
                new PlaceSuggestionDependencyValidationException(
                    message: "Place suggestion dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedPlaceSuggestionException);

            SetupCapabilities(CreatePlaceSuggestionCapabilities());

            this.placeSuggestionBrokerMock.Setup(broker =>
                broker.GetPlaceAsync(somePlaceSuggestion, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<Place> retrievePlaceTask =
                this.placeSuggestionService.RetrievePlaceAsync(
                    somePlaceSuggestion,
                    TestContext.Current.CancellationToken);

            PlaceSuggestionDependencyValidationException actualPlaceSuggestionDependencyValidationException =
                await Assert.ThrowsAsync<PlaceSuggestionDependencyValidationException>(
                    retrievePlaceTask.AsTask);

            // then
            actualPlaceSuggestionDependencyValidationException.Should().BeEquivalentTo(
                expectedPlaceSuggestionDependencyValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceSuggestionDependencyValidationException))),
                        Times.Once);

            this.placeSuggestionBrokerMock.Verify(broker =>
                broker.GetPlaceAsync(somePlaceSuggestion, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ProviderFailures))]
        public async Task ShouldThrowDependencyExceptionOnRetrievePlaceIfProviderFailsAndLogItAsync(
            Exception providerException)
        {
            // given
            PlaceSuggestion somePlaceSuggestion = CreateRandomPlaceSuggestion();

            var failedPlaceSuggestionDependencyException =
                new FailedPlaceSuggestionDependencyException(
                    message: "Failed place suggestion dependency error occurred, contact support.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedPlaceSuggestionDependencyException =
                new PlaceSuggestionDependencyException(
                    message: "Place suggestion dependency error occurred, contact support.",
                    innerException: failedPlaceSuggestionDependencyException);

            SetupCapabilities(CreatePlaceSuggestionCapabilities());

            this.placeSuggestionBrokerMock.Setup(broker =>
                broker.GetPlaceAsync(somePlaceSuggestion, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<Place> retrievePlaceTask =
                this.placeSuggestionService.RetrievePlaceAsync(
                    somePlaceSuggestion,
                    TestContext.Current.CancellationToken);

            PlaceSuggestionDependencyException actualPlaceSuggestionDependencyException =
                await Assert.ThrowsAsync<PlaceSuggestionDependencyException>(
                    retrievePlaceTask.AsTask);

            // then
            actualPlaceSuggestionDependencyException.Should().BeEquivalentTo(
                expectedPlaceSuggestionDependencyException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceSuggestionDependencyException))),
                        Times.Once);

            this.placeSuggestionBrokerMock.Verify(broker =>
                broker.GetPlaceAsync(somePlaceSuggestion, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task ShouldThrowDependencyExceptionOnRetrievePlaceIfTimeoutOccursAndLogItAsync(
            bool isInnerTokenCancelled)
        {
            // given
            PlaceSuggestion somePlaceSuggestion = CreateRandomPlaceSuggestion();

            // HttpClient reports its own timeout with an inner token that is already cancelled.
            var operationCanceledException =
                new OperationCanceledException(new CancellationToken(canceled: isInnerTokenCancelled));

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutPlaceSuggestionException =
                new TimeoutPlaceSuggestionException(
                    message: "Failed place suggestion timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedPlaceSuggestionDependencyException =
                new PlaceSuggestionDependencyException(
                    message: "Place suggestion dependency error occurred, contact support.",
                    innerException: timeoutPlaceSuggestionException);

            SetupCapabilities(CreatePlaceSuggestionCapabilities());

            this.placeSuggestionBrokerMock.Setup(broker =>
                broker.GetPlaceAsync(somePlaceSuggestion, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Place> retrievePlaceTask =
                this.placeSuggestionService.RetrievePlaceAsync(
                    somePlaceSuggestion,
                    TestContext.Current.CancellationToken);

            PlaceSuggestionDependencyException actualPlaceSuggestionDependencyException =
                await Assert.ThrowsAsync<PlaceSuggestionDependencyException>(
                    retrievePlaceTask.AsTask);

            // then
            actualPlaceSuggestionDependencyException.Should().BeEquivalentTo(
                expectedPlaceSuggestionDependencyException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceSuggestionDependencyException))),
                        Times.Once);

            this.placeSuggestionBrokerMock.Verify(broker =>
                broker.GetPlaceAsync(somePlaceSuggestion, It.IsAny<CancellationToken>()),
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
                this.placeSuggestionService.RetrievePlaceAsync(somePlaceSuggestion, cancelledToken);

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

            var failedPlaceSuggestionServiceException =
                new FailedPlaceSuggestionServiceException(
                    message: "Failed place suggestion service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedPlaceSuggestionServiceException =
                new PlaceSuggestionServiceException(
                    message: "Place suggestion service error occurred, contact support.",
                    innerException: failedPlaceSuggestionServiceException);

            SetupCapabilities(CreatePlaceSuggestionCapabilities());

            this.placeSuggestionBrokerMock.Setup(broker =>
                broker.GetPlaceAsync(somePlaceSuggestion, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Place> retrievePlaceTask =
                this.placeSuggestionService.RetrievePlaceAsync(
                    somePlaceSuggestion,
                    TestContext.Current.CancellationToken);

            PlaceSuggestionServiceException actualPlaceSuggestionServiceException =
                await Assert.ThrowsAsync<PlaceSuggestionServiceException>(
                    retrievePlaceTask.AsTask);

            // then
            actualPlaceSuggestionServiceException.Should().BeEquivalentTo(
                expectedPlaceSuggestionServiceException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceSuggestionServiceException))),
                        Times.Once);

            this.placeSuggestionBrokerMock.Verify(broker =>
                broker.GetPlaceAsync(somePlaceSuggestion, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
