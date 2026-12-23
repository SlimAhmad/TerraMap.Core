// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using TerraMap.Abstractions.Geofences;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Core.Models.Services.Processings.GeofenceAlerts.Exceptions;

namespace TerraMap.Core.Services.Processings.GeofenceAlerts
{
    internal partial class GeofenceAlertProcessingService
    {
        private const int MinimumRingCoordinateCount = 3;

        private static void ValidateGeofenceAlertRequest(GeofenceAlertRequest geofenceAlertRequest)
        {
            ValidateGeofenceAlertRequestIsNotNull(geofenceAlertRequest);

            Validate(
                (Rule: IsInvalid(geofenceAlertRequest.Geofences),
                    Parameter: nameof(GeofenceAlertRequest.Geofences)),

                (Rule: IsInvalid(geofenceAlertRequest.VehicleLocations),
                    Parameter: nameof(GeofenceAlertRequest.VehicleLocations)),

                (Rule: IsInvalid(geofenceAlertRequest.LeaveMarginInMeters),
                    Parameter: nameof(GeofenceAlertRequest.LeaveMarginInMeters)));
        }

        private static void ValidateGeofenceAlertRequestIsNotNull(GeofenceAlertRequest geofenceAlertRequest)
        {
            if (geofenceAlertRequest is null)
            {
                throw new NullGeofenceAlertRequestException(message: "Geofence alert request is null.");
            }
        }

        private static dynamic IsInvalid(List<Geofence> geofences) => new
        {
            Condition = geofences is null
                || geofences.All(IsValid) is false
                || geofences.DistinctBy(geofence => geofence.Id).Count() != geofences.Count,

            Message = "Every geofence needs its own id, and either an area with 3 coordinates " +
                "or a center and a radius"
        };

        private static dynamic IsInvalid(List<VehicleLocation> vehicleLocations) => new
        {
            Condition = vehicleLocations is null || vehicleLocations.All(IsValid) is false,

            Message = "Every vehicle location needs a vehicle id, the time it was recorded at, and a " +
                "coordinate with latitude between -90 and 90 and longitude between -180 and 180"
        };

        private static dynamic IsInvalid(double distance) => new
        {
            Condition = double.IsFinite(distance) is false || distance < 0,
            Message = "Value can't be below 0"
        };

        private static bool IsValid(Geofence geofence)
        {
            return string.IsNullOrWhiteSpace(geofence?.Id) is false
                && (geofence.Area is null
                    ? geofence is { Center: not null, RadiusInMeters: > 0 }
                    : geofence.Center is null
                        && geofence.Area.OuterRing?.Count >= MinimumRingCoordinateCount);
        }

        private static bool IsValid(VehicleLocation vehicleLocation)
        {
            return string.IsNullOrWhiteSpace(vehicleLocation?.VehicleId) is false
                && vehicleLocation.Location is not null
                && vehicleLocation.Location.RecordedAt != default
                && IsValid(vehicleLocation.Location.Coordinate);
        }

        private static bool IsValid(Coordinate coordinate) =>
            coordinate is { Latitude: >= -90 and <= 90, Longitude: >= -180 and <= 180 };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidGeofenceAlertRequestException =
                new InvalidGeofenceAlertRequestException(
                    message: "Geofence alert request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidGeofenceAlertRequestException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidGeofenceAlertRequestException.ThrowIfContainsErrors();
        }
    }
}
