// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Com.Mapbox.Geojson;
using Com.Mapbox.Search.Common;
using Com.Mapbox.Search.Result;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Android.Brokers.Mapboxes
{
    internal static class MapboxSearchMappings
    {
        internal static BoundingBox MapToBoundingBox(string boundingBox)
        {
            double[] edges = ReadNumbers(boundingBox);

            return BoundingBox.FromLngLats(west: edges[0], south: edges[1], east: edges[2], north: edges[3]);
        }

        internal static Point MapToPoint(string position)
        {
            double[] numbers = ReadNumbers(position);

            return Point.FromLngLat(longitude: numbers[0], latitude: numbers[1]);
        }

        internal static IList<IsoCountryCode> MapToCountryCodes(string countryCodes) =>
            countryCodes.Split(',').Select(countryCode => new IsoCountryCode(countryCode)).ToList();

        internal static MapboxFeatureResponse MapToMapboxFeatureResponse(IList<SearchResult> searchResults) =>
            new MapboxFeatureResponse { Features = searchResults.Select(MapToMapboxFeature).ToList() };

        internal static MapboxSuggestion MapToMapboxSuggestion(SearchSuggestion searchSuggestion)
        {
            return new MapboxSuggestion
            {
                Id = searchSuggestion.Id,
                Name = searchSuggestion.Name,
                FullAddress = searchSuggestion.FullAddress,
                Description = searchSuggestion.DescriptionText,
                PoiCategory = searchSuggestion.Categories?.ToList(),
                Distance = searchSuggestion.DistanceMeters?.DoubleValue(),
                IsPlace = searchSuggestion.Type is SearchSuggestionType.SearchResultSuggestion
            };
        }

        private static MapboxFeature MapToMapboxFeature(SearchResult searchResult)
        {
            return new MapboxFeature
            {
                Properties = new MapboxFeatureProperties
                {
                    Name = searchResult.Name,
                    FullAddress = searchResult.FullAddress,
                    PoiCategory = searchResult.Categories?.ToList(),

                    Coordinates = new MapboxPosition
                    {
                        Longitude = searchResult.Coordinate.Longitude(),
                        Latitude = searchResult.Coordinate.Latitude()
                    },

                    Bbox = MapToEdges(searchResult.BoundingBox),
                    Context = MapToMapboxFeatureContext(searchResult.Address)
                }
            };
        }

        private static MapboxFeatureContext MapToMapboxFeatureContext(SearchAddress searchAddress)
        {
            return searchAddress is null ? null : new MapboxFeatureContext
            {
                Address = new MapboxContextPart
                {
                    AddressNumber = searchAddress.HouseNumber,
                    StreetName = searchAddress.Street
                },

                Street = MapToContextPart(searchAddress.Street),
                Postcode = MapToContextPart(searchAddress.Postcode),
                Locality = MapToContextPart(searchAddress.Locality),
                Place = MapToContextPart(searchAddress.Place),
                Region = MapToContextPart(searchAddress.Region),

                Country = new MapboxContextPart
                {
                    Name = searchAddress.Country,
                    CountryCode = searchAddress.CountryInfo?.IsoCodeAlpha2
                }
            };
        }

        private static MapboxContextPart MapToContextPart(string name) =>
            name is null ? null : new MapboxContextPart { Name = name };

        private static double[] MapToEdges(BoundingBox boundingBox)
        {
            return boundingBox is null
                ? null
                : [boundingBox.West(), boundingBox.South(), boundingBox.East(), boundingBox.North()];
        }

        private static double[] ReadNumbers(string numbers)
        {
            return numbers.Split(',')
                .Select(number => double.Parse(number, CultureInfo.InvariantCulture))
                    .ToArray();
        }
    }
}
