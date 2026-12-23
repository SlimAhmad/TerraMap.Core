// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxPlaceSuggestions.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxPlaceSuggestions
{
    public partial class MapboxPlaceSuggestionServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRequestIsNullAndLogItAsync()
        {
            // given
            PlaceSuggestionRequest nullPlaceSuggestionRequest = null;

            var nullMapboxPlaceSuggestionRequestException =
                new NullMapboxPlaceSuggestionRequestException(
                    message: "Mapbox place suggestion request is null.");

            var expectedMapboxPlaceSuggestionValidationException =
                new MapboxPlaceSuggestionValidationException(
                    message: "Mapbox place suggestion validation error occurred, fix the errors and try again.",
                    innerException: nullMapboxPlaceSuggestionRequestException);

            // when
            ValueTask<List<PlaceSuggestion>> retrievePlaceSuggestionsTask =
                this.mapboxPlaceSuggestionService.RetrievePlaceSuggestionsAsync(
                    nullPlaceSuggestionRequest,
                    TestContext.Current.CancellationToken);

            MapboxPlaceSuggestionValidationException actualMapboxPlaceSuggestionValidationException =
                await Assert.ThrowsAsync<MapboxPlaceSuggestionValidationException>(
                    retrievePlaceSuggestionsTask.AsTask);

            // then
            actualMapboxPlaceSuggestionValidationException.Should().BeEquivalentTo(
                expectedMapboxPlaceSuggestionValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxPlaceSuggestionValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}