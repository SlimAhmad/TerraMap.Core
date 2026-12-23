// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using TerraMap.Abstractions.FleetPlans;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Samples.Logistics.Models.Deliveries;

namespace TerraMap.Samples.Logistics.Views.Pages
{
    /// <summary>
    /// Creates what the map shows: a line for each van, and a circle for each delivery in the color
    /// of its van.
    /// </summary>
    internal static class DeliveryLayers
    {
        private const string RouteSourceId = "routes";
        private const string StopSourceId = "stops";
        private const string ColorPropertyName = "color";
        private const string UnassignedColor = "#757575";
        private const string DepotColor = "#212121";

        public static MapSource CreateRouteSource(FleetPlan fleetPlan, Func<string, string> getColor)
        {
            IEnumerable<FleetRoute> fleetRoutes = fleetPlan?.Routes ?? [];

            return CreateFeatureSource(
                RouteSourceId,
                fleetRoutes.Select(fleetRoute =>
                    CreateFeature(fleetRoute.VehicleId, fleetRoute.Path, getColor(fleetRoute.VehicleId))));
        }

        public static MapSource CreateStopSource(
            Coordinate depot,
            List<Delivery> deliveries,
            FleetPlan fleetPlan,
            Func<string, string> getColor)
        {
            Dictionary<string, string> stopColors = GetStopColors(fleetPlan, getColor);

            IEnumerable<MapFeature> stops = deliveries.Select(delivery =>
                CreateFeature(
                    delivery.Name,
                    delivery.Location,
                    stopColors.GetValueOrDefault(delivery.Name, UnassignedColor)));

            return CreateFeatureSource(
                StopSourceId,
                stops.Append(CreateFeature(id: "Depot", depot, DepotColor)));
        }

        public static MapLayer CreateRouteLayer()
        {
            return CreateMapLayer(
                RouteSourceId,
                MapLayerType.Line,
                order: 1,
                (MapStyleProperties.LineColor, CreateColorValue()),
                (MapStyleProperties.LineWidth, 5),
                (MapStyleProperties.LineOpacity, 0.8));
        }

        public static MapLayer CreateStopLayer()
        {
            return CreateMapLayer(
                StopSourceId,
                MapLayerType.Circle,
                order: 2,
                (MapStyleProperties.CircleColor, CreateColorValue()),
                (MapStyleProperties.CircleRadius, 8),
                (MapStyleProperties.CircleStrokeColor, "#FFFFFF"),
                (MapStyleProperties.CircleStrokeWidth, 3));
        }

        private static Dictionary<string, string> GetStopColors(
            FleetPlan fleetPlan,
            Func<string, string> getColor)
        {
            var stopColors = new Dictionary<string, string>();

            foreach (FleetRoute fleetRoute in fleetPlan?.Routes ?? [])
            {
                foreach (FleetRouteStop fleetRouteStop in fleetRoute.Stops)
                {
                    if (fleetRouteStop.JobId is not null)
                    {
                        stopColors[fleetRouteStop.JobId] = getColor(fleetRoute.VehicleId);
                    }
                }
            }

            return stopColors;
        }

        private static FeaturePropertyValue CreateColorValue()
        {
            var featurePropertyValue = new FeaturePropertyValue();
            featurePropertyValue.PropertyName = ColorPropertyName;

            return featurePropertyValue;
        }

        private static MapFeature CreateFeature(string id, IGeometry geometry, string color)
        {
            return new MapFeature
            {
                Id = id,
                Geometry = geometry,
                Properties = new Dictionary<string, object> { [ColorPropertyName] = color }
            };
        }

        private static MapSource CreateFeatureSource(string id, IEnumerable<MapFeature> features)
        {
            return new MapSource
            {
                Id = id,
                Type = MapSourceType.Features,
                Features = features.ToList()
            };
        }

        private static MapLayer CreateMapLayer(
            string sourceId,
            MapLayerType mapLayerType,
            int order,
            params (string Name, object Value)[] styleProperties)
        {
            return new MapLayer
            {
                Id = sourceId,
                SourceId = sourceId,
                Type = mapLayerType,
                IsVisible = true,
                Order = order,
                MaximumZoom = 24,
                StyleProperties = styleProperties.ToDictionary(property => property.Name, property => property.Value)
            };
        }
    }
}
