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
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxPlaceSuggestions.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxPlaceSuggestions
{
    public partial class MapboxPlaceSuggestionServiceTests
    {
        [Theory]
        [MemberData(nameof(CriticalDependencyExceptions))]
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrieveIfMapboxCannotBeUsedAndLogItAsync(
            Exception dependencyException)
        {
            // given
            PlaceSuggestionRequest somePlaceSuggestionRequest = CreatePlaceSuggestionRequest();

            var failedMapboxPlaceSuggestionDependencyException =
                new FailedMapboxPlaceSuggestionDependencyException(
                    message: "Failed Mapbox place suggestion dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedMapboxPlaceSuggestionDependencyException =
                new MapboxPlaceSuggestionDependencyException(
                    message: "Mapbox place suggestion dependency error occurred, contact support.",
                    innerException: failedMapboxPlaceSuggestionDependencyException);

            this.mapboxSuggestionBrokerMock.Setup(broker =>
                broker.GetSuggestionsAsync(It.IsAny<MapboxSearch>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<PlaceSuggestion>> retrievePlaceSuggestionsTask =
                this.mapboxPlaceSuggestionService.RetrievePlaceSuggestionsAsync(
                    somePlaceSuggestionRequest,
                    TestContext.Current.CancellationToken);

            MapboxPlaceSuggestionDependencyException actualMapboxPlaceSuggestionDependencyException =
                await Assert.ThrowsAsync<MapboxPlaceSuggestionDependencyException>(
                    retrievePlaceSuggestionsTask.AsTask);

            // then
            actualMapboxPlaceSuggestionDependencyException.Should().BeEquivalentTo(
                expectedMapboxPlaceSuggestionDependencyException);

            this.mapboxSuggestionBrokerMock.Verify(broker =>
                broker.GetSuggestionsAsync(It.IsAny<MapboxSearch>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedMapboxPlaceSuggestionDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfMapboxFailsAndLogItAsync(
            Exception dependencyException)
        {
            // given
            PlaceSuggestionRequest somePlaceSuggestionRequest = CreatePlaceSuggestionRequest();

            var failedMapboxPlaceSuggestionDependencyException =
                new FailedMapboxPlaceSuggestionDependencyException(
                    message: "Failed Mapbox place suggestion dependency error occurred, contact support.",
                    innerException: dependencyException,
                    data: dependencyException.Data);

            var expectedMapboxPlaceSuggestionDependencyException =
                new MapboxPlaceSuggestionDependencyException(
                    message: "Mapbox place suggestion dependency error occurred, contact support.",
                    innerException: failedMapboxPlaceSuggestionDependencyException);

            this.mapboxSuggestionBrokerMock.Setup(broker =>
                broker.GetSuggestionsAsync(It.IsAny<MapboxSearch>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<PlaceSuggestion>> retrievePlaceSuggestionsTask =
                this.mapboxPlaceSuggestionService.RetrievePlaceSuggestionsAsync(
                    somePlaceSuggestionRequest,
                    TestContext.Current.CancellationToken);

            MapboxPlaceSuggestionDependencyException actualMapboxPlaceSuggestionDependencyException =
                await Assert.ThrowsAsync<MapboxPlaceSuggestionDependencyException>(
                    retrievePlaceSuggestionsTask.AsTask);

            // then
            actualMapboxPlaceSuggestionDependencyException.Should().BeEquivalentTo(
                expectedMapboxPlaceSuggestionDependencyException);

            this.mapboxSuggestionBrokerMock.Verify(broker =>
                broker.GetSuggestionsAsync(It.IsAny<MapboxSearch>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxPlaceSuggestionDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            PlaceSuggestionRequest somePlaceSuggestionRequest = CreatePlaceSuggestionRequest();
            var serviceException = new Exception(GetRandomString());

            var failedMapboxPlaceSuggestionServiceException =
                new FailedMapboxPlaceSuggestionServiceException(
                    message: "Failed Mapbox place suggestion service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedMapboxPlaceSuggestionServiceException =
                new MapboxPlaceSuggestionServiceException(
                    message: "Mapbox place suggestion service error occurred, contact support.",
                    innerException: failedMapboxPlaceSuggestionServiceException);

            this.mapboxSuggestionBrokerMock.Setup(broker =>
                broker.GetSuggestionsAsync(It.IsAny<MapboxSearch>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<PlaceSuggestion>> retrievePlaceSuggestionsTask =
                this.mapboxPlaceSuggestionService.RetrievePlaceSuggestionsAsync(
                    somePlaceSuggestionRequest,
                    TestContext.Current.CancellationToken);

            MapboxPlaceSuggestionServiceException actualMapboxPlaceSuggestionServiceException =
                await Assert.ThrowsAsync<MapboxPlaceSuggestionServiceException>(
                    retrievePlaceSuggestionsTask.AsTask);

            // then
            actualMapboxPlaceSuggestionServiceException.Should().BeEquivalentTo(
                expectedMapboxPlaceSuggestionServiceException);

            this.mapboxSuggestionBrokerMock.Verify(broker =>
                broker.GetSuggestionsAsync(It.IsAny<MapboxSearch>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxPlaceSuggestionServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync()
        {
            // given
            PlaceSuggestionRequest somePlaceSuggestionRequest = CreatePlaceSuggestionRequest();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutMapboxPlaceSuggestionException =
                new TimeoutMapboxPlaceSuggestionException(
                    message: "Failed Mapbox place suggestion timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedMapboxPlaceSuggestionDependencyException =
                new MapboxPlaceSuggestionDependencyException(
                    message: "Mapbox place suggestion dependency error occurred, contact support.",
                    innerException: timeoutMapboxPlaceSuggestionException);

            this.mapboxSuggestionBrokerMock.Setup(broker =>
                broker.GetSuggestionsAsync(It.IsAny<MapboxSearch>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<PlaceSuggestion>> retrievePlaceSuggestionsTask =
                this.mapboxPlaceSuggestionService.RetrievePlaceSuggestionsAsync(
                    somePlaceSuggestionRequest,
                    TestContext.Current.CancellationToken);

            MapboxPlaceSuggestionDependencyException actualMapboxPlaceSuggestionDependencyException =
                await Assert.ThrowsAsync<MapboxPlaceSuggestionDependencyException>(
                    retrievePlaceSuggestionsTask.AsTask);

            // then
            actualMapboxPlaceSuggestionDependencyException.Should().BeEquivalentTo(
                expectedMapboxPlaceSuggestionDependencyException);

            this.mapboxSuggestionBrokerMock.Verify(broker =>
                broker.GetSuggestionsAsync(It.IsAny<MapboxSearch>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxPlaceSuggestionDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            PlaceSuggestionRequest somePlaceSuggestionRequest = CreatePlaceSuggestionRequest();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<List<PlaceSuggestion>> retrievePlaceSuggestionsTask =
                this.mapboxPlaceSuggestionService.RetrievePlaceSuggestionsAsync(
                    somePlaceSuggestionRequest,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrievePlaceSuggestionsTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
