// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Geometries;
using TerraMap.Core.Models.Services.Foundations.Addresses.Exceptions;

namespace TerraMap.Core.Services.Foundations.Addresses
{
    internal partial class AddressService
    {
        private static void ValidateAddressRequestOnRetrieve(AddressRequest addressRequest)
        {
            ValidateAddressRequestIsNotNull(addressRequest);

            Validate(
                (Rule: IsNotOne(addressRequest.Query, addressRequest.Coordinate),
                    Parameter: nameof(AddressRequest.Query)),

                (Rule: IsOutsideWorld(addressRequest.Coordinate), Parameter: nameof(AddressRequest.Coordinate)),
                (Rule: IsOutsideWorld(addressRequest.Bounds), Parameter: nameof(AddressRequest.Bounds)),
                (Rule: IsInvalid(addressRequest.CountryCodes), Parameter: nameof(AddressRequest.CountryCodes)),

                (Rule: IsInvalid(addressRequest.MaximumResultCount),
                    Parameter: nameof(AddressRequest.MaximumResultCount)));
        }

        private static void ValidateAddressRequestIsNotNull(AddressRequest addressRequest)
        {
            if (addressRequest is null)
            {
                throw new NullAddressRequestException(message: "Address request is null.");
            }
        }

        private static dynamic IsNotOne(string query, Coordinate coordinate) => new
        {
            Condition = string.IsNullOrWhiteSpace(query) == coordinate is null,
            Message = "Either a text or a coordinate is required"
        };

        private static dynamic IsInvalid(List<string> countryCodes) => new
        {
            Condition = countryCodes is not null && countryCodes.All(IsCountryCode) is false,
            Message = "Two-letter country codes are required"
        };

        private static bool IsCountryCode(string countryCode) =>
            countryCode is { Length: 2 } && countryCode.All(char.IsAsciiLetter);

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
            var invalidAddressRequestException =
                new InvalidAddressRequestException(
                    message: "Address request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidAddressRequestException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidAddressRequestException.ThrowIfContainsErrors();
        }
    }
}
