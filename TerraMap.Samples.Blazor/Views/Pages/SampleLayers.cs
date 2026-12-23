// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geofences;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Samples.Blazor.Models.Drivers;
using TerraMap.Samples.Blazor.Models.Routes;

namespace TerraMap.Samples.Blazor.Views.Pages
{
    /// <summary>
    /// Creates the shapes that the sample shows around Lagos.
    /// </summary>
    internal static class SampleLayers
    {
        public const string CarImageId = "car";
        private const string RideSourceId = "ride";
        private const string TripId = "trip";
        private const string FeatureSourceId = "shapes";
        private const string GeofenceSourceId = "zones";
        private const string PinImageId = "pin";

        public static MapSource CreateFeatureSource()
        {
            var route = new LineString
            {
                Coordinates =
                [
                    CreateCoordinate(latitude: 6.5774, longitude: 3.3212),
                    CreateCoordinate(latitude: 6.5550, longitude: 3.3670),
                    CreateCoordinate(latitude: 6.5244, longitude: 3.3792),
                    CreateCoordinate(latitude: 6.4698, longitude: 3.3852),
                    CreateCoordinate(latitude: 6.4281, longitude: 3.4219)
                ]
            };

            var zone = new Polygon
            {
                OuterRing =
                [
                    CreateCoordinate(latitude: 6.62, longitude: 3.44),
                    CreateCoordinate(latitude: 6.62, longitude: 3.54),
                    CreateCoordinate(latitude: 6.54, longitude: 3.54),
                    CreateCoordinate(latitude: 6.54, longitude: 3.44)
                ]
            };

            return new MapSource
            {
                Id = FeatureSourceId,
                Type = MapSourceType.Features,
                Features =
                [
                    new MapFeature
                    {
                        Id = "Marker",
                        Geometry = CreateCoordinate(latitude: 6.5244, longitude: 3.3792)
                    },
                    new MapFeature { Id = "Route", Geometry = route },
                    new MapFeature { Id = "Zone", Geometry = zone }
                ]
            };
        }

        public static MapImage CreatePinImage(byte[] content)
        {
            return new MapImage
            {
                Id = PinImageId,
                Content = content,
                PixelRatio = 2
            };
        }

        public static MapImage CreateCarImage(byte[] content)
        {
            return new MapImage
            {
                Id = CarImageId,
                Content = content,
                PixelRatio = 2.5
            };
        }

        public static MapSource CreateRideSource()
        {
            return new MapSource
            {
                Id = RideSourceId,
                Type = MapSourceType.Features,
                Features =
                [
                    new MapFeature
                    {
                        Id = TripId,
                        Geometry = new LineString { Coordinates = LagosRoutes.Trip }
                    },
                    new MapFeature { Id = "Pickup", Geometry = LagosRoutes.Trip[0] },
                    new MapFeature { Id = "Destination", Geometry = LagosRoutes.Trip[^1] }
                ]
            };
        }

        public static MapLayer CreateTripLayer()
        {
            return CreateMapLayer(
                id: TripId,
                RideSourceId,
                MapLayerType.Line,
                order: 1,
                (MapStyleProperties.LineColor, "#2E7D32"),
                (MapStyleProperties.LineWidth, 5));
        }

        public static MapLayer CreateStopLayer()
        {
            return CreateMapLayer(
                id: "stops",
                RideSourceId,
                MapLayerType.Circle,
                order: 2,
                (MapStyleProperties.CircleColor, "#2E7D32"),
                (MapStyleProperties.CircleRadius, 8),
                (MapStyleProperties.CircleStrokeColor, "#FFFFFF"),
                (MapStyleProperties.CircleStrokeWidth, 3));
        }

        public static MapLayer CreateZoneLayer()
        {
            return CreateMapLayer(
                id: "zone",
                FeatureSourceId,
                MapLayerType.Fill,
                order: 1,
                (MapStyleProperties.FillColor, "#1565C0"),
                (MapStyleProperties.FillOpacity, 0.25),
                (MapStyleProperties.FillOutlineColor, "#1565C0"));
        }

        public static MapSource CreateGeofenceSource(List<Geofence> geofences)
        {
            return new MapSource
            {
                Id = GeofenceSourceId,
                Type = MapSourceType.Features,

                Features = geofences.Select(geofence => new MapFeature
                {
                    Id = geofence.Id,
                    Geometry = LagosZones.CreateOutline(geofence)
                }).ToList()
            };
        }

        public static MapLayer CreateGeofenceLayer()
        {
            return CreateMapLayer(
                id: GeofenceSourceId,
                GeofenceSourceId,
                MapLayerType.Fill,
                order: 1,
                (MapStyleProperties.FillColor, "#1565C0"),
                (MapStyleProperties.FillOpacity, 0.25),
                (MapStyleProperties.FillOutlineColor, "#1565C0"));
        }

        public static MapLayer CreateRouteLayer()
        {
            return CreateMapLayer(
                id: "route",
                FeatureSourceId,
                MapLayerType.Line,
                order: 2,
                (MapStyleProperties.LineColor, "#6A1B9A"),
                (MapStyleProperties.LineWidth, 5));
        }

        public static MapLayer CreateMarkerLayer()
        {
            return CreateMapLayer(
                id: "marker",
                FeatureSourceId,
                MapLayerType.Symbol,
                order: 3,
                (MapStyleProperties.IconImage, PinImageId),
                (MapStyleProperties.IconAnchor, "bottom"));
        }

        private static MapLayer CreateMapLayer(
            string id,
            string mapSourceId,
            MapLayerType mapLayerType,
            int order,
            params (string Name, object Value)[] styles)
        {
            var mapLayer = new MapLayer
            {
                Id = id,
                SourceId = mapSourceId,
                Type = mapLayerType,
                Order = order,
                IsVisible = true,
                MaximumZoom = 22,
                IsHitTestable = true,
                StyleProperties = new Dictionary<string, object>()
            };

            foreach ((string name, object value) in styles)
            {
                mapLayer.StyleProperties[name] = value;
            }

            return mapLayer;
        }

        private static Coordinate CreateCoordinate(double latitude, double longitude) =>
            new Coordinate { Latitude = latitude, Longitude = longitude };
    }
}
