// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Valhalla.Models.Brokers.Valhallas;

namespace TerraMap.Providers.Valhalla.Services.Foundations.ValhallaRoutes
{
    internal partial class ValhallaRouteService
    {
        private const string SuccessCode = "Ok";
        private const string ResponseFormat = "osrm";
        private const string ResponseShapeFormat = "geojson";
        private const int MaximumAlternativeCount = 2;
        private const string NoRouteCode = "NoRoute";
        private const string NoSegmentCode = "NoSegment";

        private static ValhallaRouteRequest MapToValhallaRouteRequest(RouteRequest routeRequest)
        {
            return new ValhallaRouteRequest
            {
                Locations = routeRequest.Waypoints.Select(ValhallaRouteMappings.MapToValhallaLocation).ToList(),
                Costing = ValhallaRouteMappings.MapToCosting(routeRequest.Profile),
                CostingOptions = MapToCostingOptions(routeRequest.Profile, routeRequest.Vehicle),
                Alternates = MapToAlternateCount(routeRequest),
                Language = routeRequest.Language,
                Format = ResponseFormat,
                ShapeFormat = ResponseShapeFormat
            };
        }

        // Valhalla assumes a usual truck or car for each measure that isn't given.
        private static ValhallaCostingOptions MapToCostingOptions(RouteProfile routeProfile, RouteVehicle routeVehicle)
        {
            return (routeProfile, routeVehicle) switch
            {
                (_, null) => null,

                (RouteProfile.Trucking, _) => new ValhallaCostingOptions
                {
                    Truck = new ValhallaVehicleOptions
                    {
                        Height = routeVehicle.HeightInMeters,
                        Width = routeVehicle.WidthInMeters,
                        Length = routeVehicle.LengthInMeters,
                        Weight = routeVehicle.WeightInTonnes,
                        AxleLoad = routeVehicle.AxleLoadInTonnes,
                        Hazmat = routeVehicle.IsCarryingHazardousGoods
                    }
                },

                (RouteProfile.Driving, _) => new ValhallaCostingOptions
                {
                    Auto = new ValhallaVehicleOptions
                    {
                        Height = routeVehicle.HeightInMeters,
                        Width = routeVehicle.WidthInMeters
                    }
                },

                _ => null
            };
        }

        // Valhalla has alternatives only between two points.
        private static int MapToAlternateCount(RouteRequest routeRequest)
        {
            return routeRequest.IsAlternativesIncluded && routeRequest.Waypoints.Count is 2
                ? MaximumAlternativeCount
                : 0;
        }

        // Valhalla says that there is no way through the waypoints with a code instead of a route.
        private static List<Route> MapToRoutes(ValhallaRouteResponse valhallaRouteResponse)
        {
            return valhallaRouteResponse.Code is SuccessCode
                ? valhallaRouteResponse.Routes.Select(ValhallaRouteMappings.MapToRoute).ToList()
                : [];
        }
    }
}
