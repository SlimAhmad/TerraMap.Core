// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxPlaceSuggestions.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxPlaceSuggestions
{
    public partial class MapboxPlaceSuggestionServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrievePlaceIfPlaceSuggestionIsNullAndLogItAsync()
        {
            // given
            PlaceSuggestion nullPlaceSuggestion = null;

            var nullMapboxPlaceSuggestionException =
                new NullMapboxPlaceSuggestionException(message: "Mapbox place suggestion is null.");

            var expectedMapboxPlaceSuggestionValidationException =
                new MapboxPlaceSuggestionValidationException(
                    message: "Mapbox place suggestion validation error occurred, fix the errors and try again.",
                    innerException: nullMapboxPlaceSuggestionException);

            // when
            ValueTask<Place> retrievePlaceTask =
                this.mapboxPlaceSuggestionService.RetrievePlaceAsync(
                    nullPlaceSuggestion,
                    TestContext.Current.CancellationToken);

            MapboxPlaceSuggestionValidationException actualMapboxPlaceSuggestionValidationException =
                await Assert.ThrowsAsync<MapboxPlaceSuggestionValidationException>(
                    retrievePlaceTask.AsTask);

            // then
            actualMapboxPlaceSuggestionValidationException.Should().BeEquivalentTo(
                expectedMapboxPlaceSuggestionValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxPlaceSuggestionValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData(" ")]
        public async Task ShouldThrowValidationExceptionOnRetrievePlaceIfPlaceSuggestionIsInvalidAndLogItAsync(
            string invalidId)
        {
            // given
            PlaceSuggestion invalidPlaceSuggestion = CreatePlaceSuggestion();
            invalidPlaceSuggestion.Id = invalidId;

            var invalidMapboxPlaceSuggestionException =
                new InvalidMapboxPlaceSuggestionException(
                    message: "Mapbox place suggestion is invalid, fix the errors and try again.");

            invalidMapboxPlaceSuggestionException.AddData(
                key: nameof(PlaceSuggestion.Id),
                values: "Text is required");

            var expectedMapboxPlaceSuggestionValidationException =
                new MapboxPlaceSuggestionValidationException(
                    message: "Mapbox place suggestion validation error occurred, fix the errors and try again.",
                    innerException: invalidMapboxPlaceSuggestionException);

            // when
            ValueTask<Place> retrievePlaceTask =
                this.mapboxPlaceSuggestionService.RetrievePlaceAsync(
                    invalidPlaceSuggestion,
                    TestContext.Current.CancellationToken);

            MapboxPlaceSuggestionValidationException actualMapboxPlaceSuggestionValidationException =
                await Assert.ThrowsAsync<MapboxPlaceSuggestionValidationException>(
                    retrievePlaceTask.AsTask);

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