// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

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
        public async Task ShouldThrowValidationExceptionOnRetrievePlaceIfPlaceSuggestionIsNullAndLogItAsync()
        {
            // given
            PlaceSuggestion nullPlaceSuggestion = null;

            var nullPlaceSuggestionException =
                new NullPlaceSuggestionException(message: "Place suggestion is null.");

            var expectedPlaceSuggestionValidationException =
                new PlaceSuggestionValidationException(
                    message: "Place suggestion validation error occurred, fix the errors and try again.",
                    innerException: nullPlaceSuggestionException);

            // when
            ValueTask<Place> retrievePlaceTask =
                this.placeSuggestionService.RetrievePlaceAsync(
                    nullPlaceSuggestion,
                    TestContext.Current.CancellationToken);

            PlaceSuggestionValidationException actualPlaceSuggestionValidationException =
                await Assert.ThrowsAsync<PlaceSuggestionValidationException>(
                    retrievePlaceTask.AsTask);

            // then
            actualPlaceSuggestionValidationException.Should().BeEquivalentTo(
                expectedPlaceSuggestionValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceSuggestionValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task ShouldThrowValidationExceptionOnRetrievePlaceIfPlaceSuggestionIsInvalidAndLogItAsync(
            string invalidId)
        {
            // given
            PlaceSuggestion invalidPlaceSuggestion = CreateRandomPlaceSuggestion();
            invalidPlaceSuggestion.Id = invalidId;

            var invalidPlaceSuggestionException =
                new InvalidPlaceSuggestionException(
                    message: "Place suggestion is invalid, fix the errors and try again.");

            invalidPlaceSuggestionException.AddData(
                key: nameof(PlaceSuggestion.Id),
                values: "Text is required");

            var expectedPlaceSuggestionValidationException =
                new PlaceSuggestionValidationException(
                    message: "Place suggestion validation error occurred, fix the errors and try again.",
                    innerException: invalidPlaceSuggestionException);

            // when
            ValueTask<Place> retrievePlaceTask =
                this.placeSuggestionService.RetrievePlaceAsync(
                    invalidPlaceSuggestion,
                    TestContext.Current.CancellationToken);

            PlaceSuggestionValidationException actualPlaceSuggestionValidationException =
                await Assert.ThrowsAsync<PlaceSuggestionValidationException>(
                    retrievePlaceTask.AsTask);

            // then
            actualPlaceSuggestionValidationException.Should().BeEquivalentTo(
                expectedPlaceSuggestionValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceSuggestionValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrievePlaceIfPlaceSuggestionsAreNotSupportedAndLogItAsync()
        {
            // given
            PlaceSuggestion somePlaceSuggestion = CreateRandomPlaceSuggestion();
            PlaceSuggestionCapabilities noPlaceSuggestionCapabilities = null;

            var notSupportedPlaceSuggestionException =
                new NotSupportedPlaceSuggestionException(
                    message: "Place suggestions are not supported, no place suggestion provider is registered.");

            var expectedPlaceSuggestionValidationException =
                new PlaceSuggestionValidationException(
                    message: "Place suggestion validation error occurred, fix the errors and try again.",
                    innerException: notSupportedPlaceSuggestionException);

            SetupCapabilities(noPlaceSuggestionCapabilities);

            // when
            ValueTask<Place> retrievePlaceTask =
                this.placeSuggestionService.RetrievePlaceAsync(
                    somePlaceSuggestion,
                    TestContext.Current.CancellationToken);

            PlaceSuggestionValidationException actualPlaceSuggestionValidationException =
                await Assert.ThrowsAsync<PlaceSuggestionValidationException>(
                    retrievePlaceTask.AsTask);

            // then
            actualPlaceSuggestionValidationException.Should().BeEquivalentTo(
                expectedPlaceSuggestionValidationException);

            VerifyCapabilitiesCall();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedPlaceSuggestionValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
