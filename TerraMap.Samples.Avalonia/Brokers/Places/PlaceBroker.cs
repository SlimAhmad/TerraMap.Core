// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Providers.Nominatim;
using TerraMap.Providers.Nominatim.Models.Configurations;

namespace TerraMap.Samples.Avalonia.Brokers.Places
{
    /// <summary>
    /// Searches for places. Without a provider it uses OpenStreetMap's own Nominatim server, whose
    /// policy allows one request a second and no searching while the user types. A real app needs its
    /// own server.
    /// </summary>
    public sealed class PlaceBroker : IAsyncDisposable
    {
        private const string PlaceServerUrl = "https://nominatim.openstreetmap.org";
        private const string UserAgent = "TerraMapSample/0.1 (+https://github.com/SlimAhmad/TerraMap.Core)";
        private static readonly IPlaceSuggestionProvider noPlaceSuggestionProvider = null;
        private readonly TerraMapClient terraMapClient;

        public PlaceBroker()
            : this(CreateNominatimPlaceProvider(), noPlaceSuggestionProvider)
        { }

        /// <param name="placeSuggestionProvider">
        /// Suggests places while the user types, or null if the server doesn't allow that.
        /// </param>
        public PlaceBroker(IPlaceProvider placeProvider, IPlaceSuggestionProvider placeSuggestionProvider)
        {
            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.PlaceProvider = placeProvider;
            terraMapConfiguration.PlaceSuggestionProvider = placeSuggestionProvider;
            this.terraMapClient = new TerraMapClient(terraMapConfiguration);
            AreSuggestionsSupported = placeSuggestionProvider is not null;
            Credit = placeSuggestionProvider?.Capabilities.Attribution;
        }

        public bool AreSuggestionsSupported { get; }

        /// <summary>
        /// Gets the credit to show with the results, or null if the map already shows it.
        /// </summary>
        public string Credit { get; }

        /// <param name="center">Where to look first, or null for anywhere.</param>
        public ValueTask<List<Place>> GetPlacesAsync(
            string query,
            Coordinate center,
            CancellationToken cancellationToken)
        {
            var placeRequest = new PlaceRequest
            {
                Query = query,
                Center = center,
                Language = "en",
                MaximumResultCount = 6
            };

            return this.terraMapClient.PlaceClient.RetrievePlacesAsync(placeRequest, cancellationToken);
        }

        /// <param name="center">Where to look first, or null for anywhere.</param>
        public ValueTask<List<PlaceSuggestion>> GetPlaceSuggestionsAsync(
            string query,
            Coordinate center,
            CancellationToken cancellationToken)
        {
            var placeSuggestionRequest = new PlaceSuggestionRequest
            {
                Query = query,
                Center = center,
                Language = "en",
                MaximumResultCount = 6
            };

            return this.terraMapClient.PlaceClient.RetrievePlaceSuggestionsAsync(
                placeSuggestionRequest,
                cancellationToken);
        }

        public ValueTask<Place> GetPlaceAsync(
            PlaceSuggestion placeSuggestion,
            CancellationToken cancellationToken) =>
            this.terraMapClient.PlaceClient.RetrievePlaceAsync(placeSuggestion, cancellationToken);

        public ValueTask DisposeAsync() =>
            this.terraMapClient.DisposeAsync();

        private static NominatimPlaceProvider CreateNominatimPlaceProvider()
        {
            var nominatimConfiguration = new NominatimConfiguration
            {
                ServerUrl = PlaceServerUrl,
                UserAgent = UserAgent
            };

            return new NominatimPlaceProvider(nominatimConfiguration);
        }
    }
}
