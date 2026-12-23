// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Core.Models.Services.Foundations.GeofencePresences;
using TerraMap.Core.Models.Services.Foundations.GeofencePresences.Exceptions;

namespace TerraMap.Core.Services.Foundations.GeofencePresences
{
    internal partial class GeofencePresenceService
    {
        private static void ValidateVehicleId(string vehicleId) =>
            Validate((Rule: IsInvalid(vehicleId), Parameter: nameof(vehicleId)));

        private static void ValidateGeofencePresence(GeofencePresence geofencePresence)
        {
            ValidateGeofencePresenceIsNotNull(geofencePresence);

            Validate(
                (Rule: IsInvalid(geofencePresence.VehicleId), Parameter: nameof(GeofencePresence.VehicleId)),
                (Rule: IsInvalid(geofencePresence.GeofenceIds), Parameter: nameof(GeofencePresence.GeofenceIds)));
        }

        private static void ValidateGeofencePresenceIsNotNull(GeofencePresence geofencePresence)
        {
            if (geofencePresence is null)
            {
                throw new NullGeofencePresenceException(message: "Geofence presence is null.");
            }
        }

        private static dynamic IsInvalid(string text) => new
        {
            Condition = string.IsNullOrWhiteSpace(text),
            Message = "Text is required"
        };

        private static dynamic IsInvalid(List<string> ids) => new
        {
            Condition = ids is null,
            Message = "Ids are required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidGeofencePresenceException =
                new InvalidGeofencePresenceException(
                    message: "Geofence presence is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidGeofencePresenceException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidGeofencePresenceException.ThrowIfContainsErrors();
        }
    }
}
