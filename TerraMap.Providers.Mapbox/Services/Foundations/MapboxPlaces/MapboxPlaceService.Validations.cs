// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Places;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxPlaces.Exceptions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxPlaces
{
    internal partial class MapboxPlaceService
    {
        private static void ValidatePlaceRequestIsNotNull(PlaceRequest placeRequest)
        {
            if (placeRequest is null)
            {
                throw new NullMapboxPlaceRequestException(message: "Mapbox place request is null.");
            }
        }

        private static void ValidatePlaceRequestOnRetrieve(PlaceRequest placeRequest)
        {
            ValidatePlaceRequestIsNotNull(placeRequest);

            Validate(
                (Rule: IsInvalid(placeRequest.Query), Parameter: nameof(PlaceRequest.Query)),
                (Rule: IsInvalid(placeRequest.Bounds), Parameter: nameof(PlaceRequest.Bounds)));
        }

        private static void ValidateMapboxFeatureResponse(MapboxFeatureResponse mapboxFeatureResponse)
        {
            if (mapboxFeatureResponse.Features is null)
            {
                throw new RejectedMapboxPlaceException(
                    message: "Mapbox place request was rejected by the server: " +
                        mapboxFeatureResponse.Message);
            }
        }

        private static dynamic IsInvalid(string query) => new
        {
            Condition = string.IsNullOrWhiteSpace(query),
            Message = "Text is required"
        };

        private static dynamic IsInvalid(CoordinateBounds bounds) => new
        {
            Condition = bounds is not null && bounds.West > bounds.East,
            Message = "Mapbox can't search an area that crosses the 180th meridian"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidMapboxPlaceRequestException =
                new InvalidMapboxPlaceRequestException(
                    message: "Mapbox place request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidMapboxPlaceRequestException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidMapboxPlaceRequestException.ThrowIfContainsErrors();
        }
    }
}
