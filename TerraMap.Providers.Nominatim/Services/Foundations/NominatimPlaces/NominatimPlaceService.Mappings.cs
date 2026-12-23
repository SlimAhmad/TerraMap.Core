// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Globalization;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Places;
using TerraMap.Providers.Nominatim.Models.Brokers.Nominatims;

namespace TerraMap.Providers.Nominatim.Services.Foundations.NominatimPlaces
{
    internal partial class NominatimPlaceService
    {
        // Everything but addresses.
        private const string PlaceLayers = "poi,railway,natural,manmade";
        private const double CenterMarginInDegrees = 0.25;

        private static NominatimSearch MapToNominatimSearch(PlaceRequest placeRequest)
        {
            CoordinateBounds bounds = placeRequest.Bounds ?? MapToCoordinateBounds(placeRequest.Center);

            return new NominatimSearch
            {
                Query = placeRequest.Query,
                Layer = PlaceLayers,
                ViewBox = bounds is null ? null : MapToViewBox(bounds),
                IsBounded = placeRequest.Bounds is not null,
                Language = placeRequest.Language,
                Limit = placeRequest.MaximumResultCount
            };
        }

        // Nominatim prefers results in a view box that isn't binding, so a center becomes a small one.
        private static CoordinateBounds MapToCoordinateBounds(Coordinate center)
        {
            return center is null
                ? null
                : new CoordinateBounds
                {
                    South = Math.Max(center.Latitude - CenterMarginInDegrees, -90),
                    West = Math.Max(center.Longitude - CenterMarginInDegrees, -180),
                    North = Math.Min(center.Latitude + CenterMarginInDegrees, 90),
                    East = Math.Min(center.Longitude + CenterMarginInDegrees, 180)
                };
        }

        private static Place MapToPlace(NominatimPlace nominatimPlace)
        {
            return new Place
            {
                Name = string.IsNullOrWhiteSpace(nominatimPlace.Name) ? null : nominatimPlace.Name,
                Category = nominatimPlace.Type,
                Coordinate = MapToCoordinate(nominatimPlace),
                Address = MapToAddress(nominatimPlace)
            };
        }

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
