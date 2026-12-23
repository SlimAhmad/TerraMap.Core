// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Android.Brokers.Mapboxes
{
    internal sealed partial class AndroidMapboxBroker
    {
        private static readonly string[] placeTypes = ["poi"];

        public async ValueTask<MapboxFeatureResponse> GetPlacesAsync(
            MapboxSearch mapboxSearch,
            CancellationToken cancellationToken = default) =>
            await GetFeaturesAsync(mapboxSearch, placeTypes, cancellationToken);
    }
}
