// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

// Adapted from GMap.NET (MercatorProjection.cs and PureProjection.cs).
// Copyright (c) MainSoft Technology 2026. MIT License, see THIRD-PARTY-NOTICES.

using System;
using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Tiles;

namespace TerraMap.Core.Geometries
{
    internal static class WebMercator
    {
        internal const double MaximumLatitude = 85.0511287798066;
        private const double MaximumLongitude = 180;
        private const double EarthRadiusInMeters = 6378137;

        internal static WorldPoint Project(Coordinate coordinate, double zoom, int tileSize)
        {
            double worldSize = GetWorldSize(zoom, tileSize);

            return new WorldPoint
            {
                X = GetHorizontalFraction(coordinate.Longitude) * worldSize,
                Y = GetVerticalFraction(coordinate.Latitude) * worldSize
            };
        }

        internal static Coordinate Unproject(WorldPoint worldPoint, double zoom, int tileSize)
        {
            double worldSize = GetWorldSize(zoom, tileSize);

            return new Coordinate
            {
                Latitude = GetLatitude(verticalFraction: worldPoint.Y / worldSize),
                Longitude = GetLongitude(horizontalFraction: worldPoint.X / worldSize)
            };
        }

        internal static TileCoordinate GetTileCoordinate(Coordinate coordinate, int zoom)
        {
            return new TileCoordinate
            {
                Zoom = zoom,
                X = GetTileIndex(GetHorizontalFraction(coordinate.Longitude), zoom),
                Y = GetTileIndex(GetVerticalFraction(coordinate.Latitude), zoom)
            };
        }

        internal static CoordinateBounds GetTileBounds(TileCoordinate tileCoordinate)
        {
            double tileCount = GetTileCount(tileCoordinate.Zoom);

            return new CoordinateBounds
            {
                South = GetLatitude(verticalFraction: (tileCoordinate.Y + 1) / tileCount),
                West = GetLongitude(horizontalFraction: tileCoordinate.X / tileCount),
                North = GetLatitude(verticalFraction: tileCoordinate.Y / tileCount),
                East = GetLongitude(horizontalFraction: (tileCoordinate.X + 1) / tileCount)
            };
        }

        internal static IEnumerable<TileCoordinate> GetTileCoordinates(CoordinateBounds coordinateBounds, int zoom)
        {
            long tileCount = GetTileCount(zoom);
            long firstColumn = GetTileIndex(GetHorizontalFraction(coordinateBounds.West), zoom);
            long lastColumn = GetTileIndex(GetHorizontalFraction(coordinateBounds.East), zoom);
            long firstRow = GetTileIndex(GetVerticalFraction(coordinateBounds.North), zoom);
            long lastRow = GetTileIndex(GetVerticalFraction(coordinateBounds.South), zoom);

            if (coordinateBounds.West > coordinateBounds.East)
            {
                lastColumn = Math.Min(lastColumn + tileCount, firstColumn + tileCount - 1);
            }

            for (long column = firstColumn; column <= lastColumn; column++)
            {
                for (long row = firstRow; row <= lastRow; row++)
                {
                    yield return new TileCoordinate
                    {
                        Zoom = zoom,
                        X = column % tileCount,
                        Y = row
                    };
                }
            }
        }

        internal static double GetGroundResolution(double latitude, double zoom, int tileSize)
        {
            double equatorInMeters = 2 * Math.PI * EarthRadiusInMeters;

            return Math.Cos(double.DegreesToRadians(latitude)) * equatorInMeters / GetWorldSize(zoom, tileSize);
        }

        private static long GetTileCount(int zoom) =>
            1L << zoom;

        private static double GetWorldSize(double zoom, int tileSize) =>
            tileSize * Math.Pow(2, zoom);

        private static long GetTileIndex(double fraction, int zoom)
        {
            long tileCount = GetTileCount(zoom);

            return Math.Clamp((long)Math.Floor(fraction * tileCount), min: 0, max: tileCount - 1);
        }

        private static double GetHorizontalFraction(double longitude)
        {
            double clampedLongitude = Math.Clamp(longitude, min: -MaximumLongitude, max: MaximumLongitude);

            return (clampedLongitude + 180) / 360;
        }

        private static double GetVerticalFraction(double latitude)
        {
            double clampedLatitude = Math.Clamp(latitude, min: -MaximumLatitude, max: MaximumLatitude);
            double sinLatitude = Math.Sin(double.DegreesToRadians(clampedLatitude));
            double fraction = 0.5 - Math.Log((1 + sinLatitude) / (1 - sinLatitude)) / (4 * Math.PI);

            return Math.Clamp(fraction, min: 0, max: 1);
        }

        private static double GetLongitude(double horizontalFraction) =>
            Math.Clamp(horizontalFraction, min: 0, max: 1) * 360 - 180;

        private static double GetLatitude(double verticalFraction)
        {
            double offset = 0.5 - Math.Clamp(verticalFraction, min: 0, max: 1);

            return 90 - 360 * Math.Atan(Math.Exp(-offset * 2 * Math.PI)) / Math.PI;
        }
    }
}
