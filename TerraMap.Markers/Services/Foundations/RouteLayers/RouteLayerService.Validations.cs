// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using TerraMap.Markers.Models.Routes;
using TerraMap.Markers.Models.Services.Foundations.RouteLayers.Exceptions;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses;

namespace TerraMap.Markers.Services.Foundations.RouteLayers
{
    internal partial class RouteLayerService
    {
        private static void ValidateRoute(MarkerRoute markerRoute)
        {
            if (markerRoute is null)
            {
                throw new NullRouteLayerException(message: "Route is null.");
            }
        }

        private static void ValidateRouteProgress(RouteProgress routeProgress) =>
            ValidateRoute(routeProgress?.Route);

        private static void ValidateMarkerId(string markerId) =>
            Validate((Rule: IsInvalid(markerId), Parameter: nameof(MarkerRoute.MarkerId)));

        private static dynamic IsInvalid(string text) => new
        {
            Condition = string.IsNullOrWhiteSpace(text),
            Message = "Text is required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidRouteLayerException =
                new InvalidRouteLayerException(
                    message: "Route is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidRouteLayerException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidRouteLayerException.ThrowIfContainsErrors();
        }
    }
}
