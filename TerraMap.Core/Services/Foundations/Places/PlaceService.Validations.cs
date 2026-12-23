// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Places;
using TerraMap.Core.Models.Services.Foundations.Places.Exceptions;

namespace TerraMap.Core.Services.Foundations.Places
{
    internal partial class PlaceService
    {
        private static void ValidatePlaceRequestOnRetrieve(PlaceRequest placeRequest)
        {
            ValidatePlaceRequestIsNotNull(placeRequest);
        }

        private static void ValidatePlaceRequestIsNotNull(PlaceRequest placeRequest)
        {
            if (placeRequest is null)
            {
                throw new NullPlaceRequestException(message: "Place request is null.");
            }
        }
    }
}
