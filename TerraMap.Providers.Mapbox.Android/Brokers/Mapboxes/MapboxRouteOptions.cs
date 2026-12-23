// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Com.Mapbox.Api.Directions.V5;
using Com.Mapbox.Api.Directions.V5.Models;
using Com.Mapbox.Navigation.Base.Extensions;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Providers.Mapbox.Android.Brokers.Mapboxes
{
    internal static class MapboxRouteOptions
    {
        internal static RouteOptions Create(
            string profileName,
            string coordinates,
            bool isAlternativesIncluded,
            string language,
            RouteVehicle routeVehicle)
        {
            return RouteOptionsExtensions.ApplyDefaultNavigationOptions(RouteOptions.InvokeBuilder(), profileName)
                .Coordinates(coordinates)
                    .Alternatives(Java.Lang.Boolean.ValueOf(isAlternativesIncluded))
                        .Language(language)
                            .VoiceUnits(DirectionsCriteria.Metric)
                                .MaxHeight(MapToJavaDouble(routeVehicle?.HeightInMeters))
                                    .MaxWidth(MapToJavaDouble(routeVehicle?.WidthInMeters))
                                        .MaxWeight(MapToJavaDouble(routeVehicle?.WeightInTonnes))
                                            .Build();
        }

        private static Java.Lang.Double MapToJavaDouble(double? number) =>
            number is null ? null : Java.Lang.Double.ValueOf(number.Value);
    }
}
