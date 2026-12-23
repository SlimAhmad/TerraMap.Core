// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System.Collections.Generic;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Markers.Models.Routes;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses.Exceptions;

namespace TerraMap.Markers.Services.Foundations.RouteProgresses
{
    internal partial class RouteProgressService
    {
        private static void ValidateRouteOnAddOrModify(MarkerRoute markerRoute)
        {
            if (markerRoute is null)
            {
                throw new NullRouteProgressException(message: "Route is null.");
            }

            Validate(
                (Rule: IsInvalid(markerRoute.MarkerId), Parameter: nameof(MarkerRoute.MarkerId)),
                (Rule: IsInvalid(markerRoute.Coordinates), Parameter: nameof(MarkerRoute.Coordinates)),
                (Rule: IsInvalid(markerRoute.RemainingColor), Parameter: nameof(MarkerRoute.RemainingColor)),
                (Rule: IsInvalid(markerRoute.TravelledColor), Parameter: nameof(MarkerRoute.TravelledColor)),
                (Rule: IsInvalidWidth(markerRoute.Width), Parameter: nameof(MarkerRoute.Width)));
        }

        private static void ValidateMarkers(List<MarkerAnnotation> markers)
        {
            if (markers is null)
            {
                throw new NullRouteProgressException(message: "Markers are null.");
            }
        }

        private static void ValidateMarkerId(string markerId) =>
            Validate((Rule: IsInvalid(markerId), Parameter: nameof(MarkerRoute.MarkerId)));

        private static dynamic IsInvalid(string text) => new
        {
            Condition = string.IsNullOrWhiteSpace(text),
            Message = "Text is required"
        };

        private static dynamic IsInvalid(List<Coordinate> coordinates) => new
        {
            Condition = coordinates is null || coordinates.Count < 2 || coordinates.Exists(IsInvalidCoordinate),

            Message = "The route must have at least two places, with a latitude between -90 and 90 "
                + "and a longitude between -180 and 180"
        };

        private static dynamic IsInvalidWidth(double width) => new
        {
            Condition = double.IsFinite(width) is false || width <= 0,
            Message = "Value must be more than 0"
        };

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
            var invalidRouteProgressException =
                new InvalidRouteProgressException(
                    message: "Route is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidRouteProgressException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidRouteProgressException.ThrowIfContainsErrors();
        }
    }
}
