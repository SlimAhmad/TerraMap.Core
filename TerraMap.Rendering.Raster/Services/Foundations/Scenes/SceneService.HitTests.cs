// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Raster.Geometries;
using TerraMap.Rendering.Raster.Models.Renderers;

namespace TerraMap.Rendering.Raster.Services.Foundations.Scenes
{
    internal partial class SceneService
    {
        private const double TapTolerance = 8;
        private const double SymbolTapRadius = 24;

        private async ValueTask<MapFeature> FindFeatureAsync(
            MapState mapState,
            MapLayer mapLayer,
            List<MapFeature> mapFeatures,
            ScreenPoint screenPoint)
        {
            ScreenPoint[] worldOffsets = await this.geometryBroker.GetWorldOffsetsAsync(mapState);

            foreach (MapFeature mapFeature in mapFeatures.AsEnumerable().Reverse())
            {
                MapLayer featureLayer = LayerStyle.CreateFeatureLayer(mapLayer, mapFeature);

                foreach (ScreenPoint worldOffset in worldOffsets)
                {
                    var worldPoint = new ScreenPoint(
                        X: screenPoint.X - worldOffset.X,
                        Y: screenPoint.Y - worldOffset.Y);

                    if (await IsHitAsync(mapState, featureLayer, mapFeature.Geometry, worldPoint))
                    {
                        return mapFeature;
                    }
                }
            }

            return null;
        }

        private async ValueTask<bool> IsHitAsync(
            MapState mapState,
            MapLayer mapLayer,
            IGeometry geometry,
            ScreenPoint screenPoint)
        {
            return (mapLayer.Type, geometry) switch
            {
                (MapLayerType.Fill, Polygon polygon) =>
                    await IsPolygonHitAsync(mapState, polygon, screenPoint),

                (MapLayerType.Fill, MultiPolygon multiPolygon) =>
                    await IsMultiPolygonHitAsync(mapState, multiPolygon, screenPoint),

                (MapLayerType.Line, LineString lineString) =>
                    await IsLineHitAsync(mapState, mapLayer, lineString, screenPoint),

                (MapLayerType.Circle, Coordinate coordinate) =>
                    await IsPointHitAsync(mapState, coordinate, screenPoint, GetCircleTapRadius(mapLayer)),

                (MapLayerType.Symbol, Coordinate coordinate) =>
                    await IsPointHitAsync(mapState, coordinate, screenPoint, SymbolTapRadius),

                _ => false
            };
        }

        private async ValueTask<bool> IsMultiPolygonHitAsync(
            MapState mapState,
            MultiPolygon multiPolygon,
            ScreenPoint screenPoint)
        {
            foreach (Polygon polygon in multiPolygon.Polygons)
            {
                if (await IsPolygonHitAsync(mapState, polygon, screenPoint))
                {
                    return true;
                }
            }

            return false;
        }

        private async ValueTask<bool> IsPolygonHitAsync(
            MapState mapState,
            Polygon polygon,
            ScreenPoint screenPoint)
        {
            var rings = new List<ScreenPoint[]>();

            foreach (List<Coordinate> ring in polygon.GetRings())
            {
                rings.Add(await this.geometryBroker.GetScreenPointsAsync(mapState, ring));
            }

            return await this.geometryBroker.IsInsideRingsAsync(screenPoint, rings);
        }

        private async ValueTask<bool> IsLineHitAsync(
            MapState mapState,
            MapLayer mapLayer,
            LineString lineString,
            ScreenPoint screenPoint)
        {
            ScreenPoint[] linePoints =
                await this.geometryBroker.GetScreenPointsAsync(mapState, lineString.Coordinates);

            double distance = await this.geometryBroker.GetDistanceToLineAsync(screenPoint, linePoints);
            double width = LayerStyle.GetNumber(mapLayer, MapStyleProperties.LineWidth, defaultNumber: 1);

            return distance <= width / 2 + TapTolerance;
        }

        private async ValueTask<bool> IsPointHitAsync(
            MapState mapState,
            Coordinate coordinate,
            ScreenPoint screenPoint,
            double radius)
        {
            ScreenPoint[] centerPoints =
                await this.geometryBroker.GetScreenPointsAsync(mapState, [coordinate]);

            return await this.geometryBroker.GetDistanceAsync(centerPoints[0], screenPoint) <= radius;
        }

        private static double GetCircleTapRadius(MapLayer mapLayer) =>
            LayerStyle.GetNumber(mapLayer, MapStyleProperties.CircleRadius, defaultNumber: 5) + TapTolerance;
    }
}
