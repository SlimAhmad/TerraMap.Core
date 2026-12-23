// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using SkiaSharp;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Samples.Avalonia.Views.Pages
{
    /// <summary>
    /// Creates what the trip page draws on the map.
    /// </summary>
    internal static class TripLayers
    {
        public const string CarImageId = "car";
        private const string RouteSourceId = "trip-route";
        private const string StartSourceId = "trip-start";
        private const string DestinationSourceId = "trip-destination";

        public static MapSource CreateRouteSource(List<Coordinate> path)
        {
            var mapFeatures = new List<MapFeature>();

            if (path.Count > 1)
            {
                var route = new LineString();
                route.Coordinates = path;
                mapFeatures.Add(new MapFeature { Id = "trip-route", Geometry = route });
            }

            return CreateFeatureSource(RouteSourceId, mapFeatures);
        }

        /// <param name="coordinate">Where the trip starts, or null to show nothing.</param>
        public static MapSource CreateStartSource(Coordinate coordinate) =>
            CreatePlaceSource(StartSourceId, coordinate);

        /// <param name="coordinate">Where the trip goes, or null to show nothing.</param>
        public static MapSource CreateDestinationSource(Coordinate coordinate) =>
            CreatePlaceSource(DestinationSourceId, coordinate);

        public static MapLayer CreateRouteLayer()
        {
            return new MapLayer
            {
                Id = RouteSourceId,
                SourceId = RouteSourceId,
                Type = MapLayerType.Line,
                Order = 1,
                IsVisible = true,
                MaximumZoom = 22,
                StyleProperties = new Dictionary<string, object>
                {
                    [MapStyleProperties.LineColor] = "#6A1B9A",
                    [MapStyleProperties.LineWidth] = 7
                }
            };
        }

        public static MapLayer CreateStartLayer()
        {
            return new MapLayer
            {
                Id = StartSourceId,
                SourceId = StartSourceId,
                Type = MapLayerType.Circle,
                Order = 2,
                IsVisible = true,
                MaximumZoom = 22,
                StyleProperties = new Dictionary<string, object>
                {
                    [MapStyleProperties.CircleColor] = "#1B5E20",
                    [MapStyleProperties.CircleRadius] = 8,
                    [MapStyleProperties.CircleStrokeColor] = "#FFFFFF",
                    [MapStyleProperties.CircleStrokeWidth] = 3
                }
            };
        }

        public static MapLayer CreateDestinationLayer()
        {
            return new MapLayer
            {
                Id = DestinationSourceId,
                SourceId = DestinationSourceId,
                Type = MapLayerType.Symbol,
                Order = 3,
                IsVisible = true,
                MaximumZoom = 22,
                StyleProperties = new Dictionary<string, object>
                {
                    [MapStyleProperties.IconImage] = "pin",
                    [MapStyleProperties.IconAnchor] = "bottom"
                }
            };
        }

        public static MapImage CreateCarImage()
        {
            using var bitmap = new SKBitmap(width: 60, height: 60);
            using var canvas = new SKCanvas(bitmap);
            using var paint = new SKPaint();
            paint.IsAntialias = true;
            paint.Color = SKColor.Parse("#1565C0");
            using var path = new SKPath();
            path.AddPoly([new SKPoint(30, 0), new SKPoint(56, 60), new SKPoint(30, 46), new SKPoint(4, 60)]);
            canvas.DrawPath(path, paint);
            using SKData content = bitmap.Encode(SKEncodedImageFormat.Png, quality: 100);

            return new MapImage
            {
                Id = CarImageId,
                Content = content.ToArray(),
                PixelRatio = 2
            };
        }

        private static MapSource CreatePlaceSource(string mapSourceId, Coordinate coordinate)
        {
            var mapFeatures = new List<MapFeature>();

            if (coordinate is not null)
            {
                mapFeatures.Add(new MapFeature { Id = mapSourceId, Geometry = coordinate });
            }

            return CreateFeatureSource(mapSourceId, mapFeatures);
        }

        private static MapSource CreateFeatureSource(string mapSourceId, List<MapFeature> mapFeatures)
        {
            return new MapSource
            {
                Id = mapSourceId,
                Type = MapSourceType.Features,
                Features = mapFeatures
            };
        }
    }
}
