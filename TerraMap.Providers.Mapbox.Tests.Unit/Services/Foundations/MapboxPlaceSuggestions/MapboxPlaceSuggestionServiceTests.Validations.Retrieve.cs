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

        public static TheoryData<PlaceSuggestionRequest, string, string> InvalidPlaceSuggestionRequests()
        {
            var meridianBounds = new CoordinateBounds { South = -20, West = 179, North = -10, East = -179 };

            return new TheoryData<PlaceSuggestionRequest, string, string>
            {
                { new PlaceSuggestionRequest(), nameof(PlaceSuggestionRequest.Query), "Text is required" },
                {
                    new PlaceSuggestionRequest { Query = " " },
                    nameof(PlaceSuggestionRequest.Query),
                    "Text is required"
                },
                {
                    new PlaceSuggestionRequest { Query = "bakery", Bounds = meridianBounds },
                    nameof(PlaceSuggestionRequest.Bounds),
                    "Mapbox can't search an area that crosses the 180th meridian"
                }
            };
        }

        [Theory]
        [MemberData(nameof(InvalidPlaceSuggestionRequests))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfRequestIsInvalidAndLogItAsync(
            PlaceSuggestionRequest invalidPlaceSuggestionRequest,
            string invalidParameter,
            string expectedMessage)
        {
            // given
            var invalidMapboxPlaceSuggestionRequestException =
                new InvalidMapboxPlaceSuggestionRequestException(
                    message: "Mapbox place suggestion request is invalid, fix the errors and try again.");

            invalidMapboxPlaceSuggestionRequestException.AddData(
                key: invalidParameter,
                values: expectedMessage);

            var expectedMapboxPlaceSuggestionValidationException =
                new MapboxPlaceSuggestionValidationException(
                    message: "Mapbox place suggestion validation error occurred, fix the errors and try again.",
                    innerException: invalidMapboxPlaceSuggestionRequestException);

            // when
            ValueTask<List<PlaceSuggestion>> retrievePlaceSuggestionsTask =
                this.mapboxPlaceSuggestionService.RetrievePlaceSuggestionsAsync(
                    invalidPlaceSuggestionRequest,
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
