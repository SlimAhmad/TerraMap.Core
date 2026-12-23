// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Places;
using TerraMap.Providers.Nominatim.Models.Services.Foundations.NominatimPlaces.Exceptions;

namespace TerraMap.Providers.Nominatim.Services.Foundations.NominatimPlaces
{
    internal partial class NominatimPlaceService
    {
        private static void ValidatePlaceRequestIsNotNull(PlaceRequest placeRequest)
        {
            if (placeRequest is null)
            {
                throw new NullNominatimPlaceRequestException(message: "Nominatim place request is null.");
            }
        }

        private static void ValidatePlaceRequestOnRetrieve(PlaceRequest placeRequest)
        {
            ValidatePlaceRequestIsNotNull(placeRequest);
        }
    }
}
