// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Places;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxPlaces
{
    internal partial class MapboxPlaceService
    {
        private static MapboxSearch MapToMapboxSearch(PlaceRequest placeRequest)
        {
            return new MapboxSearch
            {
                Query = placeRequest.Query,
                BoundingBox = MapboxFeatureMappings.MapToBoundingBox(placeRequest.Bounds),
                Proximity = MapboxFeatureMappings.MapToProximity(placeRequest.Center),
                Language = placeRequest.Language,
                Limit = placeRequest.MaximumResultCount
            };
        }
    }
}
