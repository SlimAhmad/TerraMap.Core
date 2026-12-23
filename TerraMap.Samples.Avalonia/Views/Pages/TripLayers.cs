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
using TerraMap.Markers.Models.Routes;

namespace TerraMap.Samples.Avalonia.Views.Pages
{
    /// <summary>
    /// Creates what the trip page draws on the map.
    /// </summary>
    internal static class TripLayers
    {
        public const string CarImageId = "car";
        public const string CarImageIdIn3D = "car-3d";
        private const string StartSourceId = "trip-start";
        private const string DestinationSourceId = "trip-destination";

        public static MarkerRoute CreateRoute(string markerId, List<Coordinate> path, bool isIn3D)
        {
            return new MarkerRoute
            {
                MarkerId = markerId,
                Coordinates = path,
                RemainingColor = "#6A1B9A",
                Width = isIn3D ? 10 : 7,
                IsOnGround = true
            };
        }

        /// <param name="coordinate">Where the trip starts, or null to show nothing.</param>
        public static MapSource CreateStartSource(Coordinate coordinate) =>
            CreatePlaceSource(StartSourceId, coordinate);

        /// <param name="coordinate">Where the trip goes, or null to show nothing.</param>
        public static MapSource CreateDestinationSource(Coordinate coordinate) =>
            CreatePlaceSource(DestinationSourceId, coordinate);

        public static MapLayer CreateStartLayer()
        {
            return new MapLayer
            {
                Id = StartSourceId,
                SourceId = StartSourceId,
                Type = MapLayerType.Circle,
                Order = 3,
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
                Order = 4,
                IsVisible = true,
                MaximumZoom = 22,
                StyleProperties = new Dictionary<string, object>
                {
                    [MapStyleProperties.IconImage] = "pin",
                    [MapStyleProperties.IconAnchor] = "bottom"
                }
            };
        }

        public static MapImage CreateCarImage() =>
            CreateArrowImage(CarImageId, width: 60, height: 60);

        // The arrow lies on the road. A map tilted by 60 degrees shows it half as long as it is,
        // so this one is twice as long and looks upright.
        public static MapImage CreateCarImageIn3D() =>
            CreateArrowImage(CarImageIdIn3D, width: 100, height: 200);

        private static MapImage CreateArrowImage(string mapImageId, int width, int height)
        {
            using var bitmap = new SKBitmap(width, height);
            using var canvas = new SKCanvas(bitmap);
            canvas.Scale(width / 60f, height / 60f);
            using var paint = new SKPaint();
            paint.IsAntialias = true;
            paint.Color = SKColor.Parse("#1565C0");
            using var path = new SKPath();
            path.AddPoly([new SKPoint(30, 0), new SKPoint(56, 60), new SKPoint(30, 46), new SKPoint(4, 60)]);
            canvas.DrawPath(path, paint);
            using SKData content = bitmap.Encode(SKEncodedImageFormat.Png, quality: 100);

            return new MapImage
            {
                Id = mapImageId,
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
