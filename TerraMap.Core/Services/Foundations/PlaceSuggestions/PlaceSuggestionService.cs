// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Brokers.PlaceSuggestions;

namespace TerraMap.Core.Services.Foundations.PlaceSuggestions
{
    internal partial class PlaceSuggestionService : IPlaceSuggestionService
    {
        private readonly IPlaceSuggestionBroker placeSuggestionBroker;
        private readonly ILoggingBroker loggingBroker;

        public PlaceSuggestionService(IPlaceSuggestionBroker placeSuggestionBroker, ILoggingBroker loggingBroker)
        {
            this.placeSuggestionBroker = placeSuggestionBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<List<PlaceSuggestion>> RetrievePlaceSuggestionsAsync(
            PlaceSuggestionRequest placeSuggestionRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidatePlaceSuggestionRequestOnRetrieve(placeSuggestionRequest);

            PlaceSuggestionCapabilities placeSuggestionCapabilities =
                await this.placeSuggestionBroker.GetPlaceSuggestionCapabilitiesAsync(cancellationToken);

            ValidatePlaceSuggestionRequestIsSupported(placeSuggestionRequest, placeSuggestionCapabilities);

            return await this.placeSuggestionBroker.GetPlaceSuggestionsAsync(
                placeSuggestionRequest,
                cancellationToken);
        }, cancellationToken);

        public ValueTask<Place> RetrievePlaceAsync(
            PlaceSuggestion placeSuggestion,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidatePlaceSuggestionOnRetrieve(placeSuggestion);

            PlaceSuggestionCapabilities placeSuggestionCapabilities =
                await this.placeSuggestionBroker.GetPlaceSuggestionCapabilitiesAsync(cancellationToken);

            ValidatePlaceSuggestionsAreSupported(placeSuggestionCapabilities);

            return await this.placeSuggestionBroker.GetPlaceAsync(placeSuggestion, cancellationToken);
        }, cancellationToken);
    }
}
