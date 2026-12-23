// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Abstractions.Annotations;
using TerraMap.Markers.Models.Cameras;
using TerraMap.Markers.Models.Services.Foundations.MarkerCameras.Exceptions;

namespace TerraMap.Markers.Services.Foundations.MarkerCameras
{
    internal partial class MarkerCameraService
    {
        private const double MaximumPitch = 85;

        private static void ValidateMarkerCameraOnFollow(MarkerCamera markerCamera, Action gestureHandler)
        {
            if (markerCamera is null)
            {
                throw new NullMarkerCameraException(message: "Marker camera is null.");
            }

            Validate(
                (Rule: IsInvalid(markerCamera.MarkerId), Parameter: nameof(MarkerCamera.MarkerId)),
                (Rule: IsInvalidZoom(markerCamera.Zoom), Parameter: nameof(MarkerCamera.Zoom)),
                (Rule: IsInvalidPitch(markerCamera.Pitch), Parameter: nameof(MarkerCamera.Pitch)),
                (Rule: IsInvalid(gestureHandler), Parameter: "GestureHandler"));
        }

        private async ValueTask ValidatePitchIsSupportedAsync(MarkerCamera markerCamera)
        {
            if (markerCamera.Pitch != 0 && await this.mapBroker.SelectIsPitchSupportedAsync() is false)
            {
                throw new InvalidMarkerCameraException(
                    message: "This map does not support pitch, set it to 0.");
            }
        }

        private static void ValidateMarkers(List<MarkerAnnotation> markers)
        {
            if (markers is null)
            {
                throw new NullMarkerCameraException(message: "Markers are null.");
            }
        }

        private static dynamic IsInvalid(string text) => new
        {
            Condition = string.IsNullOrWhiteSpace(text),
            Message = "Text is required"
        };

        private static dynamic IsInvalid(Action handler) => new
        {
            Condition = handler is null,
            Message = "Handler is required"
        };

        private static dynamic IsInvalidZoom(double zoom) => new
        {
            Condition = double.IsFinite(zoom) is false || zoom < 0,
            Message = "Value must be 0 or more"
        };

        private static dynamic IsInvalidPitch(double pitch) => new
        {
            Condition = pitch is not (>= 0 and <= MaximumPitch),
            Message = $"Value must be from 0 to {MaximumPitch}"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidMarkerCameraException =
                new InvalidMarkerCameraException(
                    message: "Marker camera is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidMarkerCameraException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidMarkerCameraException.ThrowIfContainsErrors();
        }
    }
}
