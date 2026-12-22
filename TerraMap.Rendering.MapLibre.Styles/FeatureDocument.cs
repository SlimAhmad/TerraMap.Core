// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;

namespace TerraMap.Rendering.MapLibre.Styles
{
    /// <summary>
    /// Writes and reads features as GeoJSON.
    /// </summary>
    internal static class FeatureDocument
    {
        private const string IdProperty = "terramap:id";

        internal static string Create(List<MapFeature> mapFeatures)
        {
            var featureCollection = new JsonObject
            {
                ["type"] = "FeatureCollection",
                ["features"] = new JsonArray(mapFeatures.Select(CreateFeature).ToArray())
            };

            return featureCollection.ToJsonString();
        }

        internal static string GetFeatureId(string feature)
        {
            JsonNode node = JsonNode.Parse(feature);
            JsonNode id = node["properties"]?[IdProperty] ?? node["id"];

            return id?.ToString();
        }

        private static JsonNode CreateFeature(MapFeature mapFeature)
        {
            var properties = new JsonObject();

            foreach ((string name, object value) in mapFeature.Properties ?? [])
            {
                properties[name] = JsonSerializer.SerializeToNode(value);
            }

            properties[IdProperty] = mapFeature.Id;

            return new JsonObject
            {
                ["type"] = "Feature",
                ["properties"] = properties,
                ["geometry"] = CreateGeometry(mapFeature.Geometry)
            };
        }

        private static JsonObject CreateGeometry(IGeometry geometry)
        {
            return geometry switch
            {
                Coordinate coordinate => CreateGeometry("Point", CreatePosition(coordinate)),
                LineString lineString => CreateGeometry("LineString", CreatePositions(lineString.Coordinates)),
                Polygon polygon => CreateGeometry("Polygon", CreateRings(polygon)),

                MultiPolygon multiPolygon => CreateGeometry(
                    "MultiPolygon",
                    new JsonArray(multiPolygon.Polygons.Select(CreateRings).ToArray())),

                _ => throw new NotSupportedException($"Geometry {geometry.GetType().Name} is not supported.")
            };
        }

        private static JsonObject CreateGeometry(string type, JsonNode coordinates)
        {
            return new JsonObject
            {
                ["type"] = type,
                ["coordinates"] = coordinates
            };
        }

        private static JsonNode CreateRings(Polygon polygon)
        {
            return new JsonArray(polygon.GetRings().Select(ring => CreatePositions(CloseRing(ring))).ToArray());
        }

        private static List<Coordinate> CloseRing(List<Coordinate> ring)
        {
            Coordinate first = ring[0];
            Coordinate last = ring[^1];

            return first.Latitude == last.Latitude && first.Longitude == last.Longitude
                ? ring
                : [.. ring, first];
        }

        private static JsonNode CreatePositions(List<Coordinate> coordinates) =>
            new JsonArray(coordinates.Select(CreatePosition).ToArray());

        private static JsonNode CreatePosition(Coordinate coordinate) =>
            new JsonArray(coordinate.Longitude, coordinate.Latitude);
    }
}
