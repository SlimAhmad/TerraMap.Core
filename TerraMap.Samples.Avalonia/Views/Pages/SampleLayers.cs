// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using SkiaSharp;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;

namespace TerraMap.Samples.Avalonia.Views.Pages
{
    /// <summary>
    /// Creates the shapes that the sample shows around Lagos.
    /// </summary>
    internal static class SampleLayers
    {
        private const string FeatureSourceId = "shapes";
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

        public static MapImage CreatePinImage()
        {
            using var bitmap = new SKBitmap(width: 48, height: 72);
            using var canvas = new SKCanvas(bitmap);
            using var paint = new SKPaint();
            paint.IsAntialias = true;
            paint.Color = SKColor.Parse("#C62828");
            using var path = new SKPath();
            path.AddPoly([new SKPoint(5, 36), new SKPoint(43, 36), new SKPoint(24, 72)]);
            canvas.DrawPath(path, paint);
            canvas.DrawCircle(cx: 24, cy: 24, radius: 23, paint);
            paint.Color = SKColors.White;
            canvas.DrawCircle(cx: 24, cy: 24, radius: 9, paint);
            using SKData content = bitmap.Encode(SKEncodedImageFormat.Png, quality: 100);

            return new MapImage
            {
                Id = PinImageId,
                Content = content.ToArray(),
                PixelRatio = 2
            };
        }

        public static MapLayer CreateTileLayer(string mapSourceId) =>
            CreateMapLayer(id: "tiles", mapSourceId, MapLayerType.Raster, order: 0);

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
                IsHitTestable = mapLayerType is not MapLayerType.Raster,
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
