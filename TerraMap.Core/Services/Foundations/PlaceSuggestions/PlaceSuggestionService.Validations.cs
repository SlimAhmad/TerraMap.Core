// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Core.Models.Services.Foundations.PlaceSuggestions.Exceptions;

namespace TerraMap.Core.Services.Foundations.PlaceSuggestions
{
    internal partial class PlaceSuggestionService
    {
        private static void ValidatePlaceSuggestionRequestOnRetrieve(PlaceSuggestionRequest placeSuggestionRequest)
        {
            ValidatePlaceSuggestionRequestIsNotNull(placeSuggestionRequest);

            Validate(
                (Rule: IsInvalid(placeSuggestionRequest.Query), Parameter: nameof(PlaceSuggestionRequest.Query)),
                (Rule: IsOutsideWorld(placeSuggestionRequest.Center), Parameter: nameof(PlaceSuggestionRequest.Center)),
                (Rule: IsOutsideWorld(placeSuggestionRequest.Bounds), Parameter: nameof(PlaceSuggestionRequest.Bounds)),

                (Rule: IsInvalid(placeSuggestionRequest.MaximumResultCount),
                    Parameter: nameof(PlaceSuggestionRequest.MaximumResultCount)));
        }

        private static void ValidatePlaceSuggestionRequestIsNotNull(PlaceSuggestionRequest placeSuggestionRequest)
        {
            if (placeSuggestionRequest is null)
            {
                throw new NullPlaceSuggestionRequestException(message: "Place suggestion request is null.");
            }
        }

        private static dynamic IsInvalid(string text) => new
        {
            Condition = string.IsNullOrWhiteSpace(text),
            Message = "Text is required"
        };

        private static dynamic IsInvalid(int maximumResultCount) => new
        {
            Condition = maximumResultCount < 1,
            Message = "Value must be at least 1"
        };

        private static dynamic IsOutsideWorld(Coordinate coordinate) => new
        {
            Condition = coordinate is not null && IsInWorld(coordinate.Latitude, coordinate.Longitude) is false,
            Message = "Latitude must be between -90 and 90, and longitude between -180 and 180"
        };

        private static dynamic IsOutsideWorld(CoordinateBounds bounds) => new
        {
            Condition = bounds is not null
                && (IsInWorld(bounds.South, bounds.West) is false
                    || IsInWorld(bounds.North, bounds.East) is false
                    || bounds.South > bounds.North),

            Message = "Latitudes must be between -90 and 90 with south below north, " +
                "and longitudes between -180 and 180"
        };

        private static bool IsInWorld(double latitude, double longitude) =>
            latitude is >= -90 and <= 90 && longitude is >= -180 and <= 180;

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidPlaceSuggestionRequestException =
                new InvalidPlaceSuggestionRequestException(
                    message: "Place suggestion request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidPlaceSuggestionRequestException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidPlaceSuggestionRequestException.ThrowIfContainsErrors();
        }
    }
}
