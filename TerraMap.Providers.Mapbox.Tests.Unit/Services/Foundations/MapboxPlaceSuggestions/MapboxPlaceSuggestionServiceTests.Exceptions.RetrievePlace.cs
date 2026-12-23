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
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxPlaceSuggestions.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxPlaceSuggestions
{
    public partial class MapboxPlaceSuggestionServiceTests
    {
        [Theory]
        [MemberData(nameof(CriticalDependencyExceptions))]
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrievePlaceIfMapboxCannotBeUsedAndLogItAsync(
            Exception dependencyException)
        {
            // given
            PlaceSuggestion somePlaceSuggestion = CreatePlaceSuggestion();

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
                broker.GetFeaturesBySuggestionIdAsync(somePlaceSuggestion.Id, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<Place> retrievePlaceTask =
                this.mapboxPlaceSuggestionService.RetrievePlaceAsync(
                    somePlaceSuggestion,
                    TestContext.Current.CancellationToken);

            MapboxPlaceSuggestionDependencyException actualMapboxPlaceSuggestionDependencyException =
                await Assert.ThrowsAsync<MapboxPlaceSuggestionDependencyException>(
                    retrievePlaceTask.AsTask);

            // then
            actualMapboxPlaceSuggestionDependencyException.Should().BeEquivalentTo(
                expectedMapboxPlaceSuggestionDependencyException);

            this.mapboxSuggestionBrokerMock.Verify(broker =>
                broker.GetFeaturesBySuggestionIdAsync(somePlaceSuggestion.Id, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedMapboxPlaceSuggestionDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrievePlaceIfMapboxFailsAndLogItAsync(
            Exception dependencyException)
        {
            // given
            PlaceSuggestion somePlaceSuggestion = CreatePlaceSuggestion();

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
                broker.GetFeaturesBySuggestionIdAsync(somePlaceSuggestion.Id, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<Place> retrievePlaceTask =
                this.mapboxPlaceSuggestionService.RetrievePlaceAsync(
                    somePlaceSuggestion,
                    TestContext.Current.CancellationToken);

            MapboxPlaceSuggestionDependencyException actualMapboxPlaceSuggestionDependencyException =
                await Assert.ThrowsAsync<MapboxPlaceSuggestionDependencyException>(
                    retrievePlaceTask.AsTask);

            // then
            actualMapboxPlaceSuggestionDependencyException.Should().BeEquivalentTo(
                expectedMapboxPlaceSuggestionDependencyException);

            this.mapboxSuggestionBrokerMock.Verify(broker =>
                broker.GetFeaturesBySuggestionIdAsync(somePlaceSuggestion.Id, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxPlaceSuggestionDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrievePlaceIfServiceErrorOccursAndLogItAsync()
        {
            // given
            PlaceSuggestion somePlaceSuggestion = CreatePlaceSuggestion();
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
                broker.GetFeaturesBySuggestionIdAsync(somePlaceSuggestion.Id, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Place> retrievePlaceTask =
                this.mapboxPlaceSuggestionService.RetrievePlaceAsync(
                    somePlaceSuggestion,
                    TestContext.Current.CancellationToken);

            MapboxPlaceSuggestionServiceException actualMapboxPlaceSuggestionServiceException =
                await Assert.ThrowsAsync<MapboxPlaceSuggestionServiceException>(
                    retrievePlaceTask.AsTask);

            // then
            actualMapboxPlaceSuggestionServiceException.Should().BeEquivalentTo(
                expectedMapboxPlaceSuggestionServiceException);

            this.mapboxSuggestionBrokerMock.Verify(broker =>
                broker.GetFeaturesBySuggestionIdAsync(somePlaceSuggestion.Id, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxPlaceSuggestionServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrievePlaceIfTimeoutOccursAndLogItAsync()
        {
            // given
            PlaceSuggestion somePlaceSuggestion = CreatePlaceSuggestion();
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
                broker.GetFeaturesBySuggestionIdAsync(somePlaceSuggestion.Id, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Place> retrievePlaceTask =
                this.mapboxPlaceSuggestionService.RetrievePlaceAsync(
                    somePlaceSuggestion,
                    TestContext.Current.CancellationToken);

            MapboxPlaceSuggestionDependencyException actualMapboxPlaceSuggestionDependencyException =
                await Assert.ThrowsAsync<MapboxPlaceSuggestionDependencyException>(
                    retrievePlaceTask.AsTask);

            // then
            actualMapboxPlaceSuggestionDependencyException.Should().BeEquivalentTo(
                expectedMapboxPlaceSuggestionDependencyException);

            this.mapboxSuggestionBrokerMock.Verify(broker =>
                broker.GetFeaturesBySuggestionIdAsync(somePlaceSuggestion.Id, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxPlaceSuggestionDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrievePlaceAsync()
        {
            // given
            PlaceSuggestion somePlaceSuggestion = CreatePlaceSuggestion();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<Place> retrievePlaceTask =
                this.mapboxPlaceSuggestionService.RetrievePlaceAsync(
                    somePlaceSuggestion,
                    cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrievePlaceTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
