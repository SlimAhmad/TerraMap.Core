// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Geometries;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces;

namespace TerraMap.Rendering.Raster.Geometries
{
    internal static class ScreenProjection
    {
        private const int WorldTileSize = 256;

        internal static ScreenPoint[] GetScreenPoints(MapState mapState, IReadOnlyList<Coordinate> coordinates)
        {
            WorldPoint origin = GetOrigin(mapState);
            ScreenPoint anchor = GetAnchor(mapState);
            var screenPoints = new ScreenPoint[coordinates.Count];

            for (int index = 0; index < coordinates.Count; index++)
            {
                WorldPoint worldPoint =
                    WebMercator.Project(coordinates[index], mapState.Camera.Zoom, WorldTileSize);

                var northUpPoint = new ScreenPoint(
                    X: worldPoint.X - origin.X,
                    Y: worldPoint.Y - origin.Y);

                screenPoints[index] = Turn(northUpPoint, anchor, -mapState.Camera.Bearing);
            }

            return screenPoints;
        }

        internal static Coordinate GetCoordinate(MapState mapState, ScreenPoint screenPoint)
        {
            WorldPoint origin = GetOrigin(mapState);
            ScreenPoint northUpPoint = Turn(screenPoint, GetAnchor(mapState), mapState.Camera.Bearing);

            return GetWrappedCoordinate(
                x: origin.X + northUpPoint.X,
                y: origin.Y + northUpPoint.Y,
                mapState.Camera.Zoom);
        }

        internal static ScreenPoint[] GetWorldOffsets(MapState mapState)
        {
            WorldPoint origin = GetOrigin(mapState);
            double worldSize = GetWorldSize(mapState.Camera.Zoom);
            (ScreenPoint start, ScreenPoint end) = GetNorthUpBounds(mapState);
            int firstWorld = (int)Math.Floor((origin.X + start.X) / worldSize);
            int lastWorld = (int)Math.Ceiling((origin.X + end.X) / worldSize) - 1;

            return Enumerable.Range(firstWorld, Math.Max(lastWorld - firstWorld + 1, 1))
                .Select(world => Turn(
                    screenPoint: new ScreenPoint(X: world * worldSize, Y: 0),
                    anchor: new ScreenPoint(X: 0, Y: 0),
                    degrees: -mapState.Camera.Bearing))
                    .ToArray();
        }

        internal static List<VisibleTile> GetVisibleTiles(MapState mapState, TileCapabilities tileCapabilities)
        {
            double idealZoom = mapState.Camera.Zoom + Math.Log2((double)WorldTileSize / tileCapabilities.TileSize);
            int zoom = Math.Min((int)Math.Round(idealZoom), tileCapabilities.MaximumZoom);
            var visibleTiles = new List<VisibleTile>();

            if (zoom < tileCapabilities.MinimumZoom)
            {
                return visibleTiles;
            }

            WorldPoint origin = GetOrigin(mapState);
            long tileCount = 1L << zoom;
            double size = GetWorldSize(mapState.Camera.Zoom) / tileCount;
            (ScreenPoint start, ScreenPoint end) = GetNorthUpBounds(mapState);
            long firstColumn = (long)Math.Floor((origin.X + start.X) / size);
            long lastColumn = (long)Math.Ceiling((origin.X + end.X) / size) - 1;
            long firstRow = Math.Max((long)Math.Floor((origin.Y + start.Y) / size), 0);
            long lastRow = Math.Min((long)Math.Ceiling((origin.Y + end.Y) / size), tileCount) - 1;

            for (long row = firstRow; row <= lastRow; row++)
            {
                for (long column = firstColumn; column <= lastColumn; column++)
                {
                    visibleTiles.Add(new VisibleTile
                    {
                        Coordinate = new TileCoordinate
                        {
                            Zoom = zoom,
                            X = (column % tileCount + tileCount) % tileCount,
                            Y = row
                        },
                        Left = column * size - origin.X,
                        Top = row * size - origin.Y,
                        Size = size
                    });
                }
            }

            ScreenPoint anchor = GetAnchor(mapState);

            return visibleTiles.Where(tile => IsOnScreen(mapState, tile))
                .OrderBy(tile =>
                    Math.Pow(tile.Left + size / 2 - anchor.X, 2) + Math.Pow(tile.Top + size / 2 - anchor.Y, 2))
                        .ToList();
        }

        internal static Coordinate GetPannedCenter(MapState mapState, double deltaX, double deltaY)
        {
            ScreenPoint anchor = GetAnchor(mapState);

            return GetCoordinate(mapState, new ScreenPoint(X: anchor.X - deltaX, Y: anchor.Y - deltaY));
        }

        internal static Coordinate GetZoomedCenter(MapState mapState, ScreenPoint screenPoint, double zoom)
        {
            ScreenPoint anchor = GetAnchor(mapState);
            WorldPoint origin = GetOrigin(mapState);
            ScreenPoint northUpPoint = Turn(screenPoint, anchor, mapState.Camera.Bearing);
            double scale = Math.Pow(2, zoom - mapState.Camera.Zoom);

            return GetWrappedCoordinate(
                x: (origin.X + northUpPoint.X) * scale - northUpPoint.X + anchor.X,
                y: (origin.Y + northUpPoint.Y) * scale - northUpPoint.Y + anchor.Y,
                zoom);
        }

        internal static Coordinate GetTurnedCenter(MapState mapState, ScreenPoint screenPoint, double bearing)
        {
            ScreenPoint anchor = GetAnchor(mapState);
            WorldPoint origin = GetOrigin(mapState);
            ScreenPoint northUpPoint = Turn(screenPoint, anchor, mapState.Camera.Bearing);
            ScreenPoint turnedPoint = Turn(screenPoint, anchor, bearing);

            return GetWrappedCoordinate(
                x: origin.X + northUpPoint.X - turnedPoint.X + anchor.X,
                y: origin.Y + northUpPoint.Y - turnedPoint.Y + anchor.Y,
                mapState.Camera.Zoom);
        }

        private static (ScreenPoint Start, ScreenPoint End) GetNorthUpBounds(MapState mapState)
        {
            ScreenPoint anchor = GetAnchor(mapState);

            ScreenPoint[] corners =
            [
                new ScreenPoint(X: 0, Y: 0),
                new ScreenPoint(X: mapState.Viewport.Width, Y: 0),
                new ScreenPoint(X: 0, Y: mapState.Viewport.Height),
                new ScreenPoint(X: mapState.Viewport.Width, Y: mapState.Viewport.Height)
            ];

            ScreenPoint[] northUpCorners =
                Array.ConvertAll(corners, corner => Turn(corner, anchor, mapState.Camera.Bearing));

            return (
                new ScreenPoint(northUpCorners.Min(corner => corner.X), northUpCorners.Min(corner => corner.Y)),
                new ScreenPoint(northUpCorners.Max(corner => corner.X), northUpCorners.Max(corner => corner.Y)));
        }

        private static bool IsOnScreen(MapState mapState, VisibleTile visibleTile)
        {
            (double sine, double cosine) = Math.SinCos(double.DegreesToRadians(mapState.Camera.Bearing));
            double reach = visibleTile.Size / 2 * (Math.Abs(sine) + Math.Abs(cosine));

            var northUpCenter = new ScreenPoint(
                X: visibleTile.Left + visibleTile.Size / 2,
                Y: visibleTile.Top + visibleTile.Size / 2);

            ScreenPoint center = Turn(northUpCenter, GetAnchor(mapState), -mapState.Camera.Bearing);

            return center.X + reach > 0 && center.X - reach < mapState.Viewport.Width
                && center.Y + reach > 0 && center.Y - reach < mapState.Viewport.Height;
        }

        private static ScreenPoint Turn(ScreenPoint screenPoint, ScreenPoint anchor, double degrees)
        {
            (double sine, double cosine) = Math.SinCos(double.DegreesToRadians(degrees));
            double deltaX = screenPoint.X - anchor.X;
            double deltaY = screenPoint.Y - anchor.Y;

            return new ScreenPoint(
                X: anchor.X + deltaX * cosine - deltaY * sine,
                Y: anchor.Y + deltaX * sine + deltaY * cosine);
        }

        private static Coordinate GetWrappedCoordinate(double x, double y, double zoom)
        {
            double worldSize = GetWorldSize(zoom);

            var worldPoint = new WorldPoint
            {
                X = (x % worldSize + worldSize) % worldSize,
                Y = y
            };

            return WebMercator.Unproject(worldPoint, zoom, WorldTileSize);
        }

        private static WorldPoint GetOrigin(MapState mapState)
        {
            ScreenPoint anchor = GetAnchor(mapState);
            WorldPoint center = WebMercator.Project(mapState.Camera.Center, mapState.Camera.Zoom, WorldTileSize);

            return new WorldPoint
            {
                X = center.X - anchor.X,
                Y = center.Y - anchor.Y
            };
        }

        internal static ScreenPoint GetAnchor(MapState mapState)
        {
            MapPadding padding = mapState.Padding ?? new MapPadding();

            return new ScreenPoint(
                X: (mapState.Viewport.Width + padding.Left - padding.Right) / 2,
                Y: (mapState.Viewport.Height + padding.Top - padding.Bottom) / 2);
        }

        private static double GetWorldSize(double zoom) =>
            WorldTileSize * Math.Pow(2, zoom);
    }
}
