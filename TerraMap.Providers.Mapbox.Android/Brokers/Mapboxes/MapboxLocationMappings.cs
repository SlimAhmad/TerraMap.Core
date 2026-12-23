// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using Android.OS;
using Com.Mapbox.Bindgen;
using Com.Mapbox.Common.Location;
using TerraMap.Abstractions.Locations;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Android.Brokers.Mapboxes
{
    internal static class MapboxLocationMappings
    {
        internal static LocationCls MapToLocation(Location location, bool isSimulated)
        {
            Value extra = Value.ValueOf(new Dictionary<string, Value>
            {
                [LocationExtraKeys.IsMock] = Value.ValueOf(isSimulated)
            });

            return new LocationCls.Builder()
                .Latitude(location.Coordinate.Latitude)
                    .Longitude(location.Coordinate.Longitude)
                        .Timestamp(location.RecordedAt.ToUnixTimeMilliseconds())
                            .MonotonicTimestamp(Java.Lang.Long.ValueOf(SystemClock.ElapsedRealtimeNanos()))
                                .HorizontalAccuracy(MapToJavaDouble(location.AccuracyInMeters))
                                    .Bearing(MapToJavaDouble(location.HeadingInDegrees))
                                        .Speed(MapToJavaDouble(location.SpeedInMetersPerSecond))
                                            .Altitude(MapToJavaDouble(location.AltitudeInMeters))
                                                .Extra(extra)
                                                    .Build();
        }

        internal static MapboxLocation MapToMapboxLocation(LocationCls location)
        {
            return new MapboxLocation
            {
                Latitude = location.Latitude,
                Longitude = location.Longitude,
                Time = DateTimeOffset.FromUnixTimeMilliseconds(location.Timestamp),
                Accuracy = location.HorizontalAccuracy?.DoubleValue(),
                Bearing = location.Bearing?.DoubleValue(),
                Speed = location.Speed?.DoubleValue(),
                Altitude = location.Altitude?.DoubleValue()
            };
        }

        private static Java.Lang.Double MapToJavaDouble(double? number) =>
            number is null ? null : Java.Lang.Double.ValueOf(number.Value);
    }
}
