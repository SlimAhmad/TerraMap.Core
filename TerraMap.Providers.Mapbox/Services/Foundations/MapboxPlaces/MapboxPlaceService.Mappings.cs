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

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxPlaces
{
    internal partial class MapboxPlaceService
    {
        private static MapboxSearch MapToMapboxSearch(PlaceRequest placeRequest)
        {
            return new MapboxSearch
            {
                Query = placeRequest.Query,
                BoundingBox = placeRequest.Bounds is null ? null : MapToBoundingBox(placeRequest.Bounds),
                Proximity = placeRequest.Center is null ? null : MapToProximity(placeRequest.Center),
                Language = placeRequest.Language,
                Limit = placeRequest.MaximumResultCount
            };
        }

        private static string MapToProximity(Coordinate center)
        {
            return string.Create(
                CultureInfo.InvariantCulture,
                $"{center.Longitude:0.#######},{center.Latitude:0.#######}");
        }

        private static Place MapToPlace(MapboxFeature mapboxFeature)
        {
            return new Place
            {
                Name = mapboxFeature.Properties.Name,
                Category = mapboxFeature.Properties.PoiCategory?.FirstOrDefault(),
                Coordinate = MapToCoordinate(mapboxFeature.Properties.Coordinates),
                Address = MapToAddress(mapboxFeature)
            };
        }

        private static string MapToBoundingBox(CoordinateBounds bounds)
        {
            return string.Create(
                CultureInfo.InvariantCulture,
                $"{bounds.West:0.#######},{bounds.South:0.#######},{bounds.East:0.#######},{bounds.North:0.#######}");
        }

        private static Address MapToAddress(MapboxFeature mapboxFeature)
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
