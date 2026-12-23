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
    }
}
