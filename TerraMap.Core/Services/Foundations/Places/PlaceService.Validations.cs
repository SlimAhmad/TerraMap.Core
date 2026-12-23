// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Places;
using TerraMap.Core.Models.Services.Foundations.Places.Exceptions;

namespace TerraMap.Core.Services.Foundations.Places
{
    internal partial class PlaceService
    {
        private static void ValidatePlaceRequestOnRetrieve(PlaceRequest placeRequest)
        {
            ValidatePlaceRequestIsNotNull(placeRequest);

            Validate(
                (Rule: IsInvalid(placeRequest.Query), Parameter: nameof(PlaceRequest.Query)),
                (Rule: IsOutsideWorld(placeRequest.Center), Parameter: nameof(PlaceRequest.Center)),
                (Rule: IsOutsideWorld(placeRequest.Bounds), Parameter: nameof(PlaceRequest.Bounds)),

                (Rule: IsInvalid(placeRequest.MaximumResultCount),
                    Parameter: nameof(PlaceRequest.MaximumResultCount)));
        }

        private static void ValidatePlaceRequestIsNotNull(PlaceRequest placeRequest)
        {
            if (placeRequest is null)
            {
                throw new NullPlaceRequestException(message: "Place request is null.");
            }
        }

        private static void ValidatePlaceRequestIsSupported(
            PlaceRequest placeRequest,
            PlaceCapabilities placeCapabilities)
        {
            if (placeCapabilities is null)
            {
                throw new NotSupportedPlaceException(
                    message: "Places are not supported, no place provider is registered.");
            }

            if (placeRequest.Center is not null && placeCapabilities.IsCenterSupported is false)
            {
                throw new NotSupportedPlaceException(
                    message: "Places around a coordinate are not supported by the provider.");
            }

            if (placeRequest.Bounds is not null && placeCapabilities.IsBoundsSupported is false)
            {
                throw new NotSupportedPlaceException(
                    message: "Places in an area are not supported by the provider.");
            }

            if (placeRequest.MaximumResultCount > placeCapabilities.MaximumResultCount)
            {
                throw new NotSupportedPlaceException(
                    message: $"{placeRequest.MaximumResultCount} results are not supported, " +
                        $"the provider supports up to {placeCapabilities.MaximumResultCount}.");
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
            var invalidPlaceRequestException =
                new InvalidPlaceRequestException(
                    message: "Place request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidPlaceRequestException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidPlaceRequestException.ThrowIfContainsErrors();
        }
    }
}
