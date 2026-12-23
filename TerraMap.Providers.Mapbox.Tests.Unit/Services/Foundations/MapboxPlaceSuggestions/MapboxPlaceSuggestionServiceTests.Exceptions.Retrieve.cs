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
    }
}