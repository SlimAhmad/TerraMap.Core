// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements.Exceptions;

namespace TerraMap.Markers.Services.Foundations.MarkerMovements
{
    internal partial class MarkerMovementService
    {
        private static void ValidateMarkersOnAddOrModify(List<MarkerAnnotation> markers)
        {
            if (markers is null || markers.Contains(null))
            {
                throw new NullMarkerMovementException(message: "Marker is null.");
            }

            Validate(
                (Rule: IsAnyInvalid(markers, marker => IsInvalidText(marker.Id), "Every marker must have an id"),
                Parameter: nameof(MarkerAnnotation.Id)),

                (Rule: IsAnyInvalid(
                    markers,
                    marker => IsInvalidCoordinate(marker.Coordinate),
                    "Latitude must be between -90 and 90, and longitude between -180 and 180"),
                Parameter: nameof(MarkerAnnotation.Coordinate)),

                (Rule: IsAnyInvalid(
                    markers,
                    marker => IsInvalidText(marker.ImageId),
                    "Every marker must have the id of an image"),
                Parameter: nameof(MarkerAnnotation.ImageId)),

                (Rule: IsAnyInvalid(
                    markers,
                    marker => marker.Rotation is not null && double.IsFinite(marker.Rotation.Value) is false,
                    "Value must be a finite number"),
                Parameter: nameof(MarkerAnnotation.Rotation)));
        }

        private static void ValidateMarkerId(string markerId) =>
            Validate((Rule: IsInvalid(markerId), Parameter: nameof(MarkerAnnotation.Id)));

        private static dynamic IsInvalid(string text) => new
        {
            Condition = IsInvalidText(text),
            Message = "Text is required"
        };

        private static dynamic IsAnyInvalid(
            List<MarkerAnnotation> markers,
            Predicate<MarkerAnnotation> isInvalid,
            string message) => new
        {
            Condition = markers.Exists(isInvalid),
            Message = message
        };

        private static bool IsInvalidText(string text) =>
            string.IsNullOrWhiteSpace(text);

        private static bool IsInvalidCoordinate(Coordinate coordinate)
        {
            return coordinate is not
            {
                Latitude: >= -90 and <= 90,
                Longitude: >= -180 and <= 180
            };
        }

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidMarkerMovementException =
                new InvalidMarkerMovementException(
                    message: "Marker is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidMarkerMovementException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidMarkerMovementException.ThrowIfContainsErrors();
        }
    }
}
