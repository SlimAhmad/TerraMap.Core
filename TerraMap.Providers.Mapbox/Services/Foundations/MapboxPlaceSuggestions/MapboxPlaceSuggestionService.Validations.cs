// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxPlaceSuggestions.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxPlaceSuggestions
{
    internal partial class MapboxPlaceSuggestionService
    {
        private static void ValidatePlaceSuggestionRequestIsNotNull(
            PlaceSuggestionRequest placeSuggestionRequest)
        {
            if (placeSuggestionRequest is null)
            {
                throw new NullMapboxPlaceSuggestionRequestException(
                    message: "Mapbox place suggestion request is null.");
            }
        }

        private static void ValidatePlaceSuggestionRequestOnRetrieve(
            PlaceSuggestionRequest placeSuggestionRequest)
        {
            ValidatePlaceSuggestionRequestIsNotNull(placeSuggestionRequest);

            Validate(
                new InvalidMapboxPlaceSuggestionRequestException(
                    message: "Mapbox place suggestion request is invalid, fix the errors and try again."),

                (Rule: IsInvalid(placeSuggestionRequest.Query),
                    Parameter: nameof(PlaceSuggestionRequest.Query)),

                (Rule: IsInvalid(placeSuggestionRequest.Bounds),
                    Parameter: nameof(PlaceSuggestionRequest.Bounds)));
        }

        private static void ValidatePlaceSuggestionIsNotNull(PlaceSuggestion placeSuggestion)
        {
            if (placeSuggestion is null)
            {
                throw new NullMapboxPlaceSuggestionException(message: "Mapbox place suggestion is null.");
            }
        }

        private static void ValidatePlaceSuggestionOnRetrieve(PlaceSuggestion placeSuggestion)
        {
            ValidatePlaceSuggestionIsNotNull(placeSuggestion);

            Validate(
                new InvalidMapboxPlaceSuggestionException(
                    message: "Mapbox place suggestion is invalid, fix the errors and try again."),

                (Rule: IsInvalid(placeSuggestion.Id), Parameter: nameof(PlaceSuggestion.Id)));
        }

        private static void ValidateMapboxFeatureResponse(MapboxFeatureResponse mapboxFeatureResponse)
        {
            if (mapboxFeatureResponse.Features is null)
            {
                throw new RejectedMapboxPlaceSuggestionException(
                    message: "Mapbox place suggestion was rejected: " + mapboxFeatureResponse.Message);
            }

            if (mapboxFeatureResponse.Features.Count is 0)
            {
                throw new RejectedMapboxPlaceSuggestionException(
                    message: "Mapbox place suggestion has no place.");
            }
        }

        private static dynamic IsInvalid(string text) => new
        {
            Condition = string.IsNullOrWhiteSpace(text),
            Message = "Text is required"
        };

        private static dynamic IsInvalid(CoordinateBounds bounds) => new
        {
            Condition = bounds is not null && bounds.West > bounds.East,
            Message = "Mapbox can't search an area that crosses the 180th meridian"
        };

        private static void Validate(Xeption invalidException, params (dynamic Rule, string Parameter)[] validations)
        {
            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidException.ThrowIfContainsErrors();
        }
    }
}
