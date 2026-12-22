// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

// Adapted from GMap.NET (PureProjection.cs).
// Copyright (c) MainSoft Technology 2026. MIT License, see THIRD-PARTY-NOTICES.

using System;
using System.Collections.Generic;
using System.Text;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Core.Geometries
{
    internal static class PolylineCodec
    {
        private const int CharacterOffset = 63;
        private const int ContinuationBit = 0x20;
        private const int ValueMask = 0x1f;
        private const int BitsPerCharacter = 5;
        private const int MaximumShift = 55;

        internal static string Encode(IEnumerable<Coordinate> coordinates, int precision)
        {
            double factor = Math.Pow(10, precision);
            long previousLatitude = 0;
            long previousLongitude = 0;
            var polyline = new StringBuilder();

            foreach (Coordinate coordinate in coordinates)
            {
                long latitude = ScaleDegrees(coordinate.Latitude, factor);
                long longitude = ScaleDegrees(coordinate.Longitude, factor);
                AppendValue(polyline, value: latitude - previousLatitude);
                AppendValue(polyline, value: longitude - previousLongitude);
                previousLatitude = latitude;
                previousLongitude = longitude;
            }

            return polyline.ToString();
        }

        internal static List<Coordinate> Decode(string polyline, int precision)
        {
            double factor = Math.Pow(10, precision);
            long latitude = 0;
            long longitude = 0;
            int index = 0;
            var coordinates = new List<Coordinate>();

            while (index < polyline.Length)
            {
                latitude += ReadValue(polyline, ref index);
                longitude += ReadValue(polyline, ref index);

                coordinates.Add(new Coordinate
                {
                    Latitude = latitude / factor,
                    Longitude = longitude / factor
                });
            }

            return coordinates;
        }

        private static long ScaleDegrees(double degrees, double factor) =>
            (long)Math.Round(degrees * factor, MidpointRounding.AwayFromZero);

        private static void AppendValue(StringBuilder polyline, long value)
        {
            long remainder = value < 0 ? ~(value << 1) : value << 1;

            while (remainder >= ContinuationBit)
            {
                polyline.Append((char)((ContinuationBit | (remainder & ValueMask)) + CharacterOffset));
                remainder >>= BitsPerCharacter;
            }

            polyline.Append((char)(remainder + CharacterOffset));
        }

        private static long ReadValue(string polyline, ref int index)
        {
            long value = 0;
            int shift = 0;
            int chunk;

            do
            {
                if (index >= polyline.Length || shift > MaximumShift)
                {
                    throw new FormatException("The encoded polyline is incomplete or malformed.");
                }

                chunk = polyline[index++] - CharacterOffset;

                if (chunk < 0 || chunk >= ContinuationBit * 2)
                {
                    throw new FormatException("The encoded polyline contains an invalid character.");
                }

                value |= (long)(chunk & ValueMask) << shift;
                shift += BitsPerCharacter;
            }
            while (chunk >= ContinuationBit);

            return (value & 1) == 1 ? ~(value >> 1) : value >> 1;
        }
    }
}
