// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SkiaSharp;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.Raster.Geometries;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces;

namespace TerraMap.Rendering.Raster.Services.Foundations.Surfaces
{
    internal partial class SurfaceService
    {
        private const int MaximumParentTileLevels = 6;
        private static readonly SKColor backgroundColor = new SKColor(red: 232, green: 232, blue: 232);

        private async ValueTask DrawLayerAsync(
            SKCanvas canvas,
            Scene scene,
            MapLayer mapLayer,
            DateTimeOffset currentDate)
        {
            SceneSource sceneSource = scene.Sources[mapLayer.SourceId];

            if (mapLayer.Type is MapLayerType.Raster)
            {
                await DrawTurnedTilesAsync(canvas, scene.State, mapLayer, sceneSource, currentDate);

                return;
            }

            ScreenPoint[] worldOffsets = await this.geometryBroker.GetWorldOffsetsAsync(scene.State);

            foreach (MapFeature mapFeature in sceneSource.Source.Features)
            {
                MapLayer featureLayer = LayerStyle.CreateFeatureLayer(mapLayer, mapFeature);
                await DrawFeatureAsync(canvas, scene.State, featureLayer, mapFeature.Geometry, worldOffsets);
            }
        }

        private async ValueTask DrawTurnedTilesAsync(
            SKCanvas canvas,
            MapState mapState,
            MapLayer mapLayer,
            SceneSource sceneSource,
            DateTimeOffset currentDate)
        {
            ScreenPoint anchor = await this.geometryBroker.GetAnchorAsync(mapState);

            await this.surfaceBroker.BeginTurningAsync(
                canvas,
                center: new SKPoint(x: (float)anchor.X, y: (float)anchor.Y),
                degrees: -mapState.Camera.Bearing);

            try
            {
                await DrawTilesAsync(canvas, mapState, mapLayer, sceneSource, currentDate);
            }
            finally
            {
                await this.surfaceBroker.EndTurningAsync(canvas);
            }
        }

        private async ValueTask DrawTilesAsync(
            SKCanvas canvas,
            MapState mapState,
            MapLayer mapLayer,
            SceneSource sceneSource,
            DateTimeOffset currentDate)
        {
            double opacity = LayerStyle.GetNumber(mapLayer, MapStyleProperties.RasterOpacity, defaultNumber: 1);

            List<VisibleTile> visibleTiles =
                await this.geometryBroker.GetVisibleTilesAsync(mapState, sceneSource.TileCapabilities);

            foreach (VisibleTile visibleTile in visibleTiles)
            {
                (TileImage tileImage, int level) =
                    await FindTileImageAsync(sceneSource.Source.Id, visibleTile.Coordinate);

                if (tileImage is not null)
                {
                    tileImage.UsedDate = currentDate;

                    await this.surfaceBroker.DrawImageAsync(
                        canvas,
                        tileImage.Image,
                        sourceBounds: GetSourceBounds(tileImage.Image, visibleTile.Coordinate, level),
                        targetBounds: GetTargetBounds(visibleTile, mapState),
                        opacity);
                }
            }
        }

        private async ValueTask<(TileImage TileImage, int Level)> FindTileImageAsync(
            string mapSourceId,
            TileCoordinate tileCoordinate)
        {
            for (int level = 0; level <= Math.Min(MaximumParentTileLevels, tileCoordinate.Zoom); level++)
            {
                var tileImageKey = new TileImageKey(
                    SourceId: mapSourceId,
                    Zoom: tileCoordinate.Zoom - level,
                    X: tileCoordinate.X >> level,
                    Y: tileCoordinate.Y >> level);

                TileImage tileImage = await this.surfaceBroker.SelectTileImageByKeyAsync(tileImageKey);

                if (tileImage?.Status is TileImageStatus.Loaded)
                {
                    return (tileImage, level);
                }
            }

            return (null, 0);
        }

        private static SKRect GetSourceBounds(SKImage image, TileCoordinate tileCoordinate, int level)
        {
            int partCount = 1 << level;
            float width = (float)image.Width / partCount;
            float height = (float)image.Height / partCount;

            return SKRect.Create(
                x: tileCoordinate.X % partCount * width,
                y: tileCoordinate.Y % partCount * height,
                width,
                height);
        }

        private static SKRect GetTargetBounds(VisibleTile visibleTile, MapState mapState)
        {
            double pixelRatio = mapState.Viewport.PixelRatio;

            // The edges of turned tiles cross pixels, so tiles overlap by a pixel to leave no gaps.
            double overlap = mapState.Camera.Bearing == 0 ? 0 : 1 / pixelRatio;

            return new SKRect(
                left: SnapToPixel(visibleTile.Left, pixelRatio),
                top: SnapToPixel(visibleTile.Top, pixelRatio),
                right: SnapToPixel(visibleTile.Left + visibleTile.Size + overlap, pixelRatio),
                bottom: SnapToPixel(visibleTile.Top + visibleTile.Size + overlap, pixelRatio));
        }

        private static float SnapToPixel(double position, double pixelRatio) =>
            (float)(Math.Round(position * pixelRatio) / pixelRatio);

        private async ValueTask DrawFeatureAsync(
            SKCanvas canvas,
            MapState mapState,
            MapLayer mapLayer,
            IGeometry geometry,
            ScreenPoint[] worldOffsets)
        {
            switch ((mapLayer.Type, geometry))
            {
                case (MapLayerType.Fill, Polygon polygon):
                    await DrawPolygonAsync(canvas, mapState, mapLayer, polygon, worldOffsets);
                    break;

                case (MapLayerType.Fill, MultiPolygon multiPolygon):
                    foreach (Polygon polygon in multiPolygon.Polygons)
                    {
                        await DrawPolygonAsync(canvas, mapState, mapLayer, polygon, worldOffsets);
                    }

                    break;

                case (MapLayerType.Line, LineString lineString):
                    await DrawLineAsync(canvas, mapState, mapLayer, lineString, worldOffsets);
                    break;

                case (MapLayerType.Circle, Coordinate coordinate):
                    await DrawCircleAsync(canvas, mapState, mapLayer, coordinate, worldOffsets);
                    break;

                case (MapLayerType.Symbol, Coordinate coordinate):
                    await DrawSymbolAsync(canvas, mapState, mapLayer, coordinate, worldOffsets);
                    break;
            }
        }

        private async ValueTask DrawPolygonAsync(
            SKCanvas canvas,
            MapState mapState,
            MapLayer mapLayer,
            Polygon polygon,
            ScreenPoint[] worldOffsets)
        {
            SKColor fillColor = LayerStyle.GetColor(
                mapLayer,
                MapStyleProperties.FillColor,
                MapStyleProperties.FillOpacity,
                defaultColor: SKColors.Black);

            SKColor outlineColor = LayerStyle.GetColor(
                mapLayer,
                MapStyleProperties.FillOutlineColor,
                MapStyleProperties.FillOpacity,
                defaultColor: SKColors.Empty);

            var rings = new List<ScreenPoint[]>();

            foreach (List<Coordinate> ring in polygon.GetRings())
            {
                rings.Add(await this.geometryBroker.GetScreenPointsAsync(mapState, [.. ring, ring[0]]));
            }

            foreach (ScreenPoint worldOffset in worldOffsets)
            {
                SKPoint[][] surfaceRings =
                    rings.Select(ring => GetSurfacePoints(ring, worldOffset)).ToArray();

                await this.surfaceBroker.DrawPolygonAsync(canvas, surfaceRings, fillColor);

                if (outlineColor.Alpha > 0)
                {
                    foreach (SKPoint[] surfaceRing in surfaceRings)
                    {
                        await this.surfaceBroker.DrawLineAsync(canvas, surfaceRing, outlineColor, width: 1);
                    }
                }
            }
        }

        private async ValueTask DrawLineAsync(
            SKCanvas canvas,
            MapState mapState,
            MapLayer mapLayer,
            LineString lineString,
            ScreenPoint[] worldOffsets)
        {
            SKColor color = LayerStyle.GetColor(
                mapLayer,
                MapStyleProperties.LineColor,
                MapStyleProperties.LineOpacity,
                defaultColor: SKColors.Black);

            double width = LayerStyle.GetNumber(mapLayer, MapStyleProperties.LineWidth, defaultNumber: 1);

            ScreenPoint[] screenPoints =
                await this.geometryBroker.GetScreenPointsAsync(mapState, lineString.Coordinates);

            foreach (ScreenPoint worldOffset in worldOffsets)
            {
                await this.surfaceBroker.DrawLineAsync(
                    canvas,
                    GetSurfacePoints(screenPoints, worldOffset),
                    color,
                    width);
            }
        }

        private async ValueTask DrawCircleAsync(
            SKCanvas canvas,
            MapState mapState,
            MapLayer mapLayer,
            Coordinate coordinate,
            ScreenPoint[] worldOffsets)
        {
            SKColor color = LayerStyle.GetColor(
                mapLayer,
                MapStyleProperties.CircleColor,
                MapStyleProperties.CircleOpacity,
                defaultColor: SKColors.Black);

            SKColor strokeColor = LayerStyle.GetColor(
                mapLayer,
                MapStyleProperties.CircleStrokeColor,
                MapStyleProperties.CircleOpacity,
                defaultColor: SKColors.Black);

            double radius = LayerStyle.GetNumber(mapLayer, MapStyleProperties.CircleRadius, defaultNumber: 5);

            double strokeWidth =
                LayerStyle.GetNumber(mapLayer, MapStyleProperties.CircleStrokeWidth, defaultNumber: 0);

            foreach (SKPoint center in await GetCopiesAsync(mapState, coordinate, worldOffsets))
            {
                await this.surfaceBroker.DrawCircleAsync(canvas, center, radius, color);

                if (strokeWidth > 0)
                {
                    await this.surfaceBroker.DrawCircleOutlineAsync(
                        canvas,
                        center,
                        radius: radius + strokeWidth / 2,
                        strokeColor,
                        strokeWidth);
                }
            }
        }

        private async ValueTask DrawSymbolAsync(
            SKCanvas canvas,
            MapState mapState,
            MapLayer mapLayer,
            Coordinate coordinate,
            ScreenPoint[] worldOffsets)
        {
            string surfaceImageId =
                LayerStyle.GetText(mapLayer, MapStyleProperties.IconImage) ?? string.Empty;

            SurfaceImage surfaceImage =
                await this.surfaceBroker.SelectSurfaceImageByIdAsync(surfaceImageId);

            if (surfaceImage is null)
            {
                return;
            }

            double opacity = LayerStyle.GetNumber(mapLayer, MapStyleProperties.IconOpacity, defaultNumber: 1);

            double rotation = LayerStyle.GetNumber(mapLayer, MapStyleProperties.IconRotation, defaultNumber: 0);

            // Such an icon points in a direction on the map, so it turns together with the map.
            if (LayerStyle.GetText(mapLayer, MapStyleProperties.IconRotationAlignment) is "map")
            {
                rotation -= mapState.Camera.Bearing;
            }

            double scale =
                LayerStyle.GetNumber(mapLayer, MapStyleProperties.IconSize, defaultNumber: 1) / surfaceImage.PixelRatio;

            float width = (float)(surfaceImage.Image.Width * scale);
            float height = (float)(surfaceImage.Image.Height * scale);
            bool isBottomAnchor = LayerStyle.GetText(mapLayer, MapStyleProperties.IconAnchor) is "bottom";

            foreach (SKPoint position in await GetCopiesAsync(mapState, coordinate, worldOffsets))
            {
                await this.surfaceBroker.DrawRotatedImageAsync(
                    canvas,
                    surfaceImage.Image,
                    sourceBounds: SKRect.Create(surfaceImage.Image.Width, surfaceImage.Image.Height),
                    targetBounds: SKRect.Create(
                        x: position.X - width / 2,
                        y: position.Y - (isBottomAnchor ? height : height / 2),
                        width,
                        height),
                    center: position,
                    rotation,
                    opacity);
            }
        }

        private async ValueTask<IEnumerable<SKPoint>> GetCopiesAsync(
            MapState mapState,
            Coordinate coordinate,
            ScreenPoint[] worldOffsets)
        {
            ScreenPoint[] screenPoints = await this.geometryBroker.GetScreenPointsAsync(mapState, [coordinate]);

            return worldOffsets.Select(worldOffset => GetSurfacePoints(screenPoints, worldOffset)[0]);
        }

        private static SKPoint[] GetSurfacePoints(ScreenPoint[] screenPoints, ScreenPoint worldOffset)
        {
            return Array.ConvertAll(screenPoints, screenPoint =>
                new SKPoint(
                    x: (float)(screenPoint.X + worldOffset.X),
                    y: (float)(screenPoint.Y + worldOffset.Y)));
        }
    }
}
