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
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Core.Models.Services.Foundations.PlaceSuggestions.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.PlaceSuggestions
{
    public partial class PlaceSuggestionServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfProviderRejectsAndLogItAsync()
        {
            // given
            PlaceSuggestionRequest somePlaceSuggestionRequest = CreateRandomPlaceSuggestionRequest();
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
                broker.GetPlaceSuggestionsAsync(somePlaceSuggestionRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<List<PlaceSuggestion>> retrievePlaceSuggestionsTask =
                this.placeSuggestionService.RetrievePlaceSuggestionsAsync(
                    somePlaceSuggestionRequest,
                    TestContext.Current.CancellationToken);

            PlaceSuggestionDependencyValidationException actualPlaceSuggestionDependencyValidationException =
                await Assert.ThrowsAsync<PlaceSuggestionDependencyValidationException>(
                    retrievePlaceSuggestionsTask.AsTask);

            // then
            actualPlaceSuggestionDependencyValidationException.Should().BeEquivalentTo(
                expectedPlaceSuggestionDependencyValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceSuggestionDependencyValidationException))),
                        Times.Once);

            this.placeSuggestionBrokerMock.Verify(broker =>
                broker.GetPlaceSuggestionsAsync(somePlaceSuggestionRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ProviderFailures))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfProviderFailsAndLogItAsync(
            Exception providerException)
        {
            // given
            PlaceSuggestionRequest somePlaceSuggestionRequest = CreateRandomPlaceSuggestionRequest();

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
                broker.GetPlaceSuggestionsAsync(somePlaceSuggestionRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<List<PlaceSuggestion>> retrievePlaceSuggestionsTask =
                this.placeSuggestionService.RetrievePlaceSuggestionsAsync(
                    somePlaceSuggestionRequest,
                    TestContext.Current.CancellationToken);

            PlaceSuggestionDependencyException actualPlaceSuggestionDependencyException =
                await Assert.ThrowsAsync<PlaceSuggestionDependencyException>(
                    retrievePlaceSuggestionsTask.AsTask);

            // then
            actualPlaceSuggestionDependencyException.Should().BeEquivalentTo(
                expectedPlaceSuggestionDependencyException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceSuggestionDependencyException))),
                        Times.Once);

            this.placeSuggestionBrokerMock.Verify(broker =>
                broker.GetPlaceSuggestionsAsync(somePlaceSuggestionRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync(
            bool isInnerTokenCancelled)
        {
            // given
            PlaceSuggestionRequest somePlaceSuggestionRequest = CreateRandomPlaceSuggestionRequest();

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
                broker.GetPlaceSuggestionsAsync(somePlaceSuggestionRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<PlaceSuggestion>> retrievePlaceSuggestionsTask =
                this.placeSuggestionService.RetrievePlaceSuggestionsAsync(
                    somePlaceSuggestionRequest,
                    TestContext.Current.CancellationToken);

            PlaceSuggestionDependencyException actualPlaceSuggestionDependencyException =
                await Assert.ThrowsAsync<PlaceSuggestionDependencyException>(
                    retrievePlaceSuggestionsTask.AsTask);

            // then
            actualPlaceSuggestionDependencyException.Should().BeEquivalentTo(
                expectedPlaceSuggestionDependencyException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceSuggestionDependencyException))),
                        Times.Once);

            this.placeSuggestionBrokerMock.Verify(broker =>
                broker.GetPlaceSuggestionsAsync(somePlaceSuggestionRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            PlaceSuggestionRequest somePlaceSuggestionRequest = CreateRandomPlaceSuggestionRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<List<PlaceSuggestion>> retrievePlaceSuggestionsTask =
                this.placeSuggestionService.RetrievePlaceSuggestionsAsync(somePlaceSuggestionRequest, cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrievePlaceSuggestionsTask.AsTask);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            PlaceSuggestionRequest somePlaceSuggestionRequest = CreateRandomPlaceSuggestionRequest();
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
                broker.GetPlaceSuggestionsAsync(somePlaceSuggestionRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<PlaceSuggestion>> retrievePlaceSuggestionsTask =
                this.placeSuggestionService.RetrievePlaceSuggestionsAsync(
                    somePlaceSuggestionRequest,
                    TestContext.Current.CancellationToken);

            PlaceSuggestionServiceException actualPlaceSuggestionServiceException =
                await Assert.ThrowsAsync<PlaceSuggestionServiceException>(
                    retrievePlaceSuggestionsTask.AsTask);

            // then
            actualPlaceSuggestionServiceException.Should().BeEquivalentTo(
                expectedPlaceSuggestionServiceException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceSuggestionServiceException))),
                        Times.Once);

            this.placeSuggestionBrokerMock.Verify(broker =>
                broker.GetPlaceSuggestionsAsync(somePlaceSuggestionRequest, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
