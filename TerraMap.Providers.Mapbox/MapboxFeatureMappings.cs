// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Globalization;
using System.Linq;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Places;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox
{
    internal static class MapboxFeatureMappings
    {
        internal static string MapToProximity(Coordinate center)
        {
            return center is null ? null : string.Create(
                CultureInfo.InvariantCulture,
                $"{center.Longitude:0.#######},{center.Latitude:0.#######}");
        }

        internal static string MapToBoundingBox(CoordinateBounds bounds)
        {
            return bounds is null ? null : string.Create(
                CultureInfo.InvariantCulture,
                $"{bounds.West:0.#######},{bounds.South:0.#######},{bounds.East:0.#######},{bounds.North:0.#######}");
        }

        internal static Place MapToPlace(MapboxFeature mapboxFeature)
        {
            return new Place
            {
                Name = mapboxFeature.Properties.Name,
                Category = mapboxFeature.Properties.PoiCategory?.FirstOrDefault(),
                Coordinate = MapToCoordinate(mapboxFeature.Properties.Coordinates),
                Address = MapToAddress(mapboxFeature)
            };
        }

        internal static Address MapToAddress(MapboxFeature mapboxFeature)
        {
            MapboxFeatureProperties properties = mapboxFeature.Properties;
            MapboxFeatureContext context = properties.Context ?? new MapboxFeatureContext();

            return new Address
            {
                Text = properties.FullAddress ?? properties.Name,
                HouseNumber = context.Address?.AddressNumber,
                Street = context.Address?.StreetName ?? context.Street?.Name,
                City = context.Place?.Name ?? context.Locality?.Name,
                Region = context.Region?.Name,
                PostalCode = context.Postcode?.Name,
                Country = context.Country?.Name,
                CountryCode = context.Country?.CountryCode?.ToUpperInvariant(),
                Coordinate = MapToCoordinate(properties.Coordinates),
                Bounds = MapToCoordinateBounds(properties.Bbox)
            };
        }

        private static Coordinate MapToCoordinate(MapboxPosition mapboxPosition) =>
            new Coordinate { Latitude = mapboxPosition.Latitude, Longitude = mapboxPosition.Longitude };

        // Mapbox's order is west, south, east, north.
        private static CoordinateBounds MapToCoordinateBounds(double[] boundingBox)
        {
            return boundingBox is not { Length: 4 }
                ? null
                : new CoordinateBounds
                {
                    South = boundingBox[1],
                    West = boundingBox[0],
                    North = boundingBox[3],
                    East = boundingBox[2]
                };
        }
    }
}
