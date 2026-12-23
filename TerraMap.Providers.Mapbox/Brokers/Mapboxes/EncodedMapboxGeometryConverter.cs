// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Brokers.Mapboxes
{
    // Reads Mapbox's "polyline6" paths: each number is the difference from the one before it in
    // millionths of a degree, written in groups of five bits, latitude first.
    internal sealed class EncodedMapboxGeometryConverter : JsonConverter<MapboxGeometry>
    {
        private const double Precision = 1e6;
        private const int CharacterOffset = 63;
        private const int GroupSize = 5;
        private const int GroupMask = 0x1f;
        private const int ContinuationFlag = 0x20;

        public override MapboxGeometry Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            if (reader.TokenType is not JsonTokenType.String)
            {
                throw new JsonException("Mapbox path should be encoded text.");
            }

            return new MapboxGeometry { Coordinates = Decode(reader.GetString()) };
        }

        public override void Write(
            Utf8JsonWriter writer,
            MapboxGeometry value,
            JsonSerializerOptions options) =>
            throw new NotSupportedException();

        private static List<double[]> Decode(string encodedPath)
        {
            var coordinates = new List<double[]>();
            int index = 0;
            long latitude = 0;
            long longitude = 0;

            while (index < encodedPath.Length)
            {
                latitude += DecodeNumber(encodedPath, ref index);
                longitude += DecodeNumber(encodedPath, ref index);
                coordinates.Add([longitude / Precision, latitude / Precision]);
            }

            return coordinates;
        }

        private static long DecodeNumber(string encodedPath, ref int index)
        {
            long number = 0;
            int shift = 0;
            int group;

            do
            {
                if (index == encodedPath.Length)
                {
                    throw new JsonException("Mapbox path ends in the middle of a number.");
                }

                group = encodedPath[index++] - CharacterOffset;
                number |= (long)(group & GroupMask) << shift;
                shift += GroupSize;
            }
            while ((group & ContinuationFlag) is not 0);

            return (number & 1) is 1 ? ~(number >> 1) : number >> 1;
        }
    }
}
