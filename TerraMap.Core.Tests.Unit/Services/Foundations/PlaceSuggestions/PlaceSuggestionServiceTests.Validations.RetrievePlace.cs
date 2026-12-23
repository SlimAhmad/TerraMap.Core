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
    }
}
