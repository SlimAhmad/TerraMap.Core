// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using TerraMap.Abstractions.Geofences;
using TerraMap.Abstractions.Geometries;
using TerraMap.Core.Models.Services.Processings.Geofences.Exceptions;

namespace TerraMap.Core.Services.Processings.Geofences
{
    internal partial class GeofenceProcessingService
    {
        private const int MinimumRingCoordinateCount = 3;

        private static void ValidateGeofences(List<Geofence> geofences)
        {
            Validate(
                (Rule: IsInvalid(geofences), Parameter: nameof(geofences)));
        }

        private static void ValidateGeofencesOnRetrieve(List<Geofence> geofences, Coordinate coordinate)
        {
            Validate(
                (Rule: IsInvalid(geofences), Parameter: nameof(geofences)),
                (Rule: IsInvalid(coordinate), Parameter: nameof(coordinate)));
        }

        private static dynamic IsInvalid(Coordinate coordinate) => new
        {
            Condition = coordinate is not { Latitude: >= -90 and <= 90, Longitude: >= -180 and <= 180 },

            Message = "A coordinate with latitude between -90 and 90 and longitude between " +
                "-180 and 180 is required"
        };

        private static dynamic IsInvalid(List<Geofence> geofences) => new
        {
            Condition = geofences is null || geofences.All(IsValid) is false,

            Message = "Every geofence needs either an area with 3 coordinates " +
                "or a center and a radius"
        };

        private static bool IsValid(Geofence geofence)
        {
            return geofence is not null
                && (geofence.Area is null
                    ? geofence is { Center: not null, RadiusInMeters: > 0 }
                    : geofence.Center is null
                        && geofence.Area.OuterRing?.Count >= MinimumRingCoordinateCount);
        }

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidGeofenceException =
                new InvalidGeofenceException(
                    message: "Geofences are invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidGeofenceException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidGeofenceException.ThrowIfContainsErrors();
        }
    }
}
