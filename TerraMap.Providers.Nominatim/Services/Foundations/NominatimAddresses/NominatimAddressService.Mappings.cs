// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Globalization;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Geometries;
using TerraMap.Providers.Nominatim.Models.Brokers.Nominatims;

namespace TerraMap.Providers.Nominatim.Services.Foundations.NominatimAddresses
{
    internal partial class NominatimAddressService
    {
        private const string AddressLayer = "address";

        private static NominatimSearch MapToNominatimSearch(AddressRequest addressRequest)
        {
            return new NominatimSearch
            {
                Query = addressRequest.Query,
                Layer = AddressLayer,
                ViewBox = addressRequest.Bounds is null ? null : MapToViewBox(addressRequest.Bounds),
                IsBounded = addressRequest.Bounds is not null,
                CountryCodes = MapToCountryCodes(addressRequest.CountryCodes),
                Language = addressRequest.Language,
                Limit = addressRequest.MaximumResultCount
            };
        }

        private static string MapToCountryCodes(List<string> countryCodes) =>
            countryCodes is { Count: > 0 } ? string.Join(",", countryCodes).ToLowerInvariant() : null;

        private static string MapToViewBox(CoordinateBounds bounds)
        {
            return string.Create(
                CultureInfo.InvariantCulture,
                $"{bounds.West:0.#######},{bounds.South:0.#######},{bounds.East:0.#######},{bounds.North:0.#######}");
        }

        private static Address MapToAddress(NominatimPlace nominatimPlace)
        {
            NominatimAddress nominatimAddress = nominatimPlace.Address ?? new NominatimAddress();

            return new Address
            {
                Text = nominatimPlace.DisplayName,
                HouseNumber = nominatimAddress.HouseNumber,
                Street = nominatimAddress.Road ?? nominatimAddress.Pedestrian,

                City = nominatimAddress.City
                    ?? nominatimAddress.Town
                    ?? nominatimAddress.Village
                    ?? nominatimAddress.Municipality
                    ?? nominatimAddress.Hamlet,

                Region = nominatimAddress.State ?? nominatimAddress.Region,
                PostalCode = nominatimAddress.Postcode,
                Country = nominatimAddress.Country,
                CountryCode = nominatimAddress.CountryCode?.ToUpperInvariant(),
                Coordinate = MapToCoordinate(nominatimPlace),
                Bounds = MapToCoordinateBounds(nominatimPlace.BoundingBox)
            };
        }

        private static Coordinate MapToCoordinate(NominatimPlace nominatimPlace) =>
            new Coordinate { Latitude = nominatimPlace.Lat, Longitude = nominatimPlace.Lon };

        // Nominatim's order is south, north, west, east.
        private static CoordinateBounds MapToCoordinateBounds(double[] boundingBox)
        {
            return boundingBox is not { Length: 4 }
                ? null
                : new CoordinateBounds
                {
                    South = boundingBox[0],
                    West = boundingBox[2],
                    North = boundingBox[1],
                    East = boundingBox[3]
                };
        }
    }
}
