// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Geometries;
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

            Validate(
                (Rule: IsInvalid(placeRequest.Query), Parameter: nameof(PlaceRequest.Query)),
                (Rule: IsInvalid(placeRequest.Bounds), Parameter: nameof(PlaceRequest.Bounds)));
        }

        private static dynamic IsInvalid(string query) => new
        {
            Condition = string.IsNullOrWhiteSpace(query),
            Message = "Text is required"
        };

        private static dynamic IsInvalid(CoordinateBounds bounds) => new
        {
            Condition = bounds is not null && bounds.West > bounds.East,
            Message = "Nominatim can't search an area that crosses the 180th meridian"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidNominatimPlaceRequestException =
                new InvalidNominatimPlaceRequestException(
                    message: "Nominatim place request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidNominatimPlaceRequestException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidNominatimPlaceRequestException.ThrowIfContainsErrors();
        }
    }
}
