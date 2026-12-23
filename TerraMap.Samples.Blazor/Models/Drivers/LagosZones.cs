// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using TerraMap.Abstractions.Geofences;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Samples.Blazor.Models.Drivers
{
    /// <summary>
    /// Zones around the roads in Lagos that the drivers of the sample use. The borders are made up.
    /// </summary>
    internal static class LagosZones
    {
        private const double MetersPerDegree = 111_320;

        public static readonly List<Geofence> Geofences =
        [
            CreateArea(id: "yaba", name: "Yaba", south: 6.496, west: 3.370, north: 6.519, east: 3.386),
            CreateArea(id: "island", name: "Lagos Island", south: 6.446, west: 3.384, north: 6.460, east: 3.398),
            CreateArea(id: "lekki", name: "Lekki", south: 6.438, west: 3.455, north: 6.450, east: 3.472),

            new Geofence
            {
                Id = "obalende",
                Name = "Obalende stand",
                Center = new Coordinate { Latitude = 6.4480, Longitude = 3.4105 },
                RadiusInMeters = 500
            }
        ];

        /// <summary>
        /// Gets the place above the middle of the zone where its name stands.
        /// </summary>
        public static Coordinate GetLabelCoordinate(Geofence geofence)
        {
            List<Coordinate> outline = CreateOutline(geofence).OuterRing;
            double north = double.MinValue;
            double west = double.MaxValue;
            double east = double.MinValue;

            foreach (Coordinate coordinate in outline)
            {
                north = Math.Max(north, coordinate.Latitude);
                west = Math.Min(west, coordinate.Longitude);
                east = Math.Max(east, coordinate.Longitude);
            }

            return new Coordinate { Latitude = north, Longitude = (west + east) / 2 };
        }

        /// <summary>
        /// Creates the shape to draw. A circle becomes a polygon with many corners.
        /// </summary>
        public static Polygon CreateOutline(Geofence geofence)
        {
            if (geofence.Area is not null)
            {
                return geofence.Area;
            }

            int cornerCount = 64;
            double latitudeRadius = geofence.RadiusInMeters / MetersPerDegree;
            double longitudeRadius = latitudeRadius / Math.Cos(double.DegreesToRadians(geofence.Center.Latitude));
            var corners = new List<Coordinate>();

            for (int index = 0; index < cornerCount; index++)
            {
                (double sine, double cosine) = Math.SinCos(Math.Tau * index / cornerCount);

                corners.Add(new Coordinate
                {
                    Latitude = geofence.Center.Latitude + latitudeRadius * sine,
                    Longitude = geofence.Center.Longitude + longitudeRadius * cosine
                });
            }

            var outline = new Polygon();
            outline.OuterRing = corners;

            return outline;
        }

        private static Geofence CreateArea(
            string id,
            string name,
            double south,
            double west,
            double north,
            double east)
        {
            return new Geofence
            {
                Id = id,
                Name = name,

                Area = new Polygon
                {
                    OuterRing =
                    [
                        new Coordinate { Latitude = south, Longitude = west },
                        new Coordinate { Latitude = south, Longitude = east },
                        new Coordinate { Latitude = north, Longitude = east },
                        new Coordinate { Latitude = north, Longitude = west }
                    ]
                }
            };
        }
    }
}
