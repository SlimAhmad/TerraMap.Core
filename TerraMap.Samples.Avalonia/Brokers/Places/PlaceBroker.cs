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
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Providers.Nominatim;
using TerraMap.Providers.Nominatim.Models.Configurations;

namespace TerraMap.Samples.Avalonia.Brokers.Places
{
    /// <summary>
    /// Searches for places on OpenStreetMap's own Nominatim server. Its policy allows one request a
    /// second and no searching while the user types. A real app needs its own server.
    /// </summary>
    public sealed class PlaceBroker : IAsyncDisposable
    {
        private const string PlaceServerUrl = "https://nominatim.openstreetmap.org";
        private const string UserAgent = "TerraMapSample/0.1 (+https://github.com/SlimAhmad/TerraMap.Core)";
        private readonly TerraMapClient terraMapClient;

        public PlaceBroker()
        {
            var nominatimConfiguration = new NominatimConfiguration
            {
                ServerUrl = PlaceServerUrl,
                UserAgent = UserAgent
            };

            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.PlaceProvider = new NominatimPlaceProvider(nominatimConfiguration);
            this.terraMapClient = new TerraMapClient(terraMapConfiguration);
        }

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

        public ValueTask DisposeAsync() =>
            this.terraMapClient.DisposeAsync();
    }
}
