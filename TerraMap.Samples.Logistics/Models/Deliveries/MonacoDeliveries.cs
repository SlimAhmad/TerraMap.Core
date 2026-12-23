// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Samples.Logistics.Models.Deliveries
{
    /// <summary>
    /// Lists the made-up deliveries of the sample. Monaco is small, so its roads load in seconds.
    /// </summary>
    internal static class MonacoDeliveries
    {
        public static readonly Coordinate Depot = CreateCoordinate(latitude: 43.7258, longitude: 7.4190);

        public static List<Delivery> CreateDeliveries()
        {
            return
            [
                new Delivery
                {
                    Name = "Casino",
                    Location = CreateCoordinate(latitude: 43.7392, longitude: 7.4277),
                    ParcelCount = 4
                },

                new Delivery
                {
                    Name = "Railway station",
                    Location = CreateCoordinate(latitude: 43.7385, longitude: 7.4195),
                    ParcelCount = 6
                },

                new Delivery
                {
                    Name = "Prince's Palace",
                    Location = CreateCoordinate(latitude: 43.7314, longitude: 7.4202),
                    ParcelCount = 3,
                    OpeningHour = 10
                },

                new Delivery
                {
                    Name = "Oceanographic Museum",
                    Location = CreateCoordinate(latitude: 43.7308, longitude: 7.4255),
                    ParcelCount = 5
                },

                new Delivery
                {
                    Name = "Port Hercules",
                    Location = CreateCoordinate(latitude: 43.7350, longitude: 7.4250),
                    ParcelCount = 8,
                    IsCold = true
                },

                new Delivery
                {
                    Name = "Larvotto beach",
                    Location = CreateCoordinate(latitude: 43.7461, longitude: 7.4340),
                    ParcelCount = 4,
                    OpeningHour = 11,
                    IsCold = true
                },

                new Delivery
                {
                    Name = "Grimaldi Forum",
                    Location = CreateCoordinate(latitude: 43.7443, longitude: 7.4318),
                    ParcelCount = 7
                },

                new Delivery
                {
                    Name = "Louis II Stadium",
                    Location = CreateCoordinate(latitude: 43.7276, longitude: 7.4155),
                    ParcelCount = 9
                },

                new Delivery
                {
                    Name = "Fontvieille harbour",
                    Location = CreateCoordinate(latitude: 43.7290, longitude: 7.4185),
                    ParcelCount = 3,
                    IsCold = true
                },

                new Delivery
                {
                    Name = "Exotic Garden",
                    Location = CreateCoordinate(latitude: 43.7315, longitude: 7.4130),
                    ParcelCount = 2
                },

                new Delivery
                {
                    Name = "Hospital",
                    Location = CreateCoordinate(latitude: 43.7290, longitude: 7.4137),
                    ParcelCount = 6,
                    OpeningHour = 9,
                    IsCold = true
                },

                new Delivery
                {
                    Name = "Condamine market",
                    Location = CreateCoordinate(latitude: 43.7347, longitude: 7.4205),
                    ParcelCount = 5,
                    IsCold = true
                }
            ];
        }

        private static Coordinate CreateCoordinate(double latitude, double longitude) =>
            new Coordinate { Latitude = latitude, Longitude = longitude };
    }
}
