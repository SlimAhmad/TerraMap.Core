// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Geometries;
using TerraMap.Providers.Nominatim.Models.Services.Foundations.NominatimAddresses.Exceptions;

namespace TerraMap.Providers.Nominatim.Services.Foundations.NominatimAddresses
{
    internal partial class NominatimAddressService
    {
        private static void ValidateAddressRequestIsNotNull(AddressRequest addressRequest)
        {
            if (addressRequest is null)
            {
                throw new NullNominatimAddressRequestException(message: "Nominatim address request is null.");
            }
        }

        private static void ValidateAddressRequestOnRetrieve(AddressRequest addressRequest)
        {
            ValidateAddressRequestIsNotNull(addressRequest);

            Validate(
                (Rule: IsInvalid(addressRequest.Query, addressRequest.Coordinate),
                    Parameter: nameof(AddressRequest.Query)),

                (Rule: IsInvalid(addressRequest.Bounds), Parameter: nameof(AddressRequest.Bounds)));
        }

        private static dynamic IsInvalid(string query, Coordinate coordinate) => new
        {
            Condition = string.IsNullOrWhiteSpace(query) && coordinate is null,
            Message = "Either a text or a coordinate is required"
        };

        private static dynamic IsInvalid(CoordinateBounds bounds) => new
        {
            Condition = bounds is not null && bounds.West > bounds.East,
            Message = "Nominatim can't search an area that crosses the 180th meridian"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidNominatimAddressRequestException =
                new InvalidNominatimAddressRequestException(
                    message: "Nominatim address request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidNominatimAddressRequestException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidNominatimAddressRequestException.ThrowIfContainsErrors();
        }
    }
}
