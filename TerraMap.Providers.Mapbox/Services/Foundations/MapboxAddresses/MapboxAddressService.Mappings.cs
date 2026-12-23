// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Addresses;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxAddresses
{
    internal partial class MapboxAddressService
    {
        private static MapboxSearch MapToMapboxSearch(AddressRequest addressRequest)
        {
            return new MapboxSearch
            {
                Query = addressRequest.Query,
                BoundingBox = MapboxFeatureMappings.MapToBoundingBox(addressRequest.Bounds),
                CountryCodes = MapToCountryCodes(addressRequest.CountryCodes),
                Language = addressRequest.Language,
                Limit = addressRequest.MaximumResultCount
            };
        }

        private static string MapToCountryCodes(List<string> countryCodes) =>
            countryCodes is { Count: > 0 } ? string.Join(",", countryCodes).ToLowerInvariant() : null;
    }
}
