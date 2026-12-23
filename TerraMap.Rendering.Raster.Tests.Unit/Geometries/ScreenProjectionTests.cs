// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.Raster.Geometries;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces;

namespace TerraMap.Rendering.Raster.Tests.Unit.Geometries
{
    public partial class ScreenProjectionTests
    {
        private const double Precision = 0.000001;

        [Fact]
        public void ShouldPutCameraCenterInMiddleOfViewport()
        {
            // given
            MapState mapState = CreateMapState(latitude: 6.5, longitude: 3.4, zoom: 7.3);

            // when
            ScreenPoint[] screenPoints = ScreenProjection.GetScreenPoints(mapState, [mapState.Camera.Center]);

            // then
            screenPoints.Single().X.Should().BeApproximately(400, Precision);
            screenPoints.Single().Y.Should().BeApproximately(300, Precision);
        }

        [Fact]
        public void ShouldPutCameraCenterInMiddleOfSpaceThatPaddingLeaves()
        {
            // given
            MapState mapState = CreateMapState(latitude: 6.5, longitude: 3.4, zoom: 7.3);

            mapState.Padding = new MapPadding
            {
                Left = 100,
                Bottom = 40
            };

            // when
            ScreenPoint[] screenPoints = ScreenProjection.GetScreenPoints(mapState, [mapState.Camera.Center]);

            // then
            screenPoints.Single().X.Should().BeApproximately(450, Precision);
            screenPoints.Single().Y.Should().BeApproximately(280, Precision);
        }

        [Theory]
        [InlineData(0, 0)]
        [InlineData(123.4, 567.8)]
        [InlineData(800, 600)]
        public void ShouldGetCoordinateThatProjectsBackToSamePoint(double x, double y)
        {
            // given
            MapState mapState = CreateMapState(latitude: 51.5, longitude: -0.1, zoom: 9.6);

            // when
            Coordinate coordinate = ScreenProjection.GetCoordinate(mapState, new ScreenPoint(x, y));
            ScreenPoint[] screenPoints = ScreenProjection.GetScreenPoints(mapState, [coordinate]);

            // then
            screenPoints.Single().X.Should().BeApproximately(x, Precision);
            screenPoints.Single().Y.Should().BeApproximately(y, Precision);
        }

        [Fact]
        public void ShouldWrapCoordinateAcrossAntimeridian()
        {
            // given
            MapState mapState = CreateMapState(latitude: 0, longitude: 180, zoom: 2);

            // when
            Coordinate coordinate = ScreenProjection.GetCoordinate(mapState, new ScreenPoint(X: 528, Y: 300));

            // then
            coordinate.Longitude.Should().BeApproximately(-135, Precision);
        }

        [Theory]
        [InlineData(0, 5, new double[] { 0 })]
        [InlineData(180, 5, new double[] { 0, 8192 })]
        [InlineData(-180, 5, new double[] { -8192, 0 })]
        public void ShouldGetOffsetOfEveryWorldOnScreen(double longitude, double zoom, double[] expectedOffsets)
        {
            // given
            MapState mapState = CreateMapState(latitude: 0, longitude, zoom);

            // when
            ScreenPoint[] actualOffsets = ScreenProjection.GetWorldOffsets(mapState);

            // then
            actualOffsets.Should().Equal(expectedOffsets.Select(offset => new ScreenPoint(X: offset, Y: 0)));
        }

        [Fact]
        public void ShouldGetTilesThatCoverViewportFromCenterOutwards()
        {
            // given
            MapState mapState = CreateMapState(latitude: 0, longitude: 0, zoom: 4);

            // when
            List<VisibleTile> visibleTiles = ScreenProjection.GetVisibleTiles(mapState, CreateTileCapabilities());

            // then
            visibleTiles.Should().HaveCount(16);
            visibleTiles.All(tile => tile.Coordinate.Zoom == 4 && tile.Size == 256).Should().BeTrue();

            visibleTiles.GetRange(index: 0, count: 4).Select(tile => (tile.Coordinate.X, tile.Coordinate.Y))
                .Should().BeEquivalentTo([(7L, 7L), (8L, 7L), (7L, 8L), (8L, 8L)]);

            VisibleTile centerTile =
                visibleTiles.Single(tile => tile.Coordinate.X == 8 && tile.Coordinate.Y == 8);

            centerTile.Left.Should().BeApproximately(400, Precision);
            centerTile.Top.Should().BeApproximately(300, Precision);
        }

        [Fact]
        public void ShouldRepeatTilesWhenWorldIsNarrowerThanViewport()
        {
            // given
            MapState mapState = CreateMapState(latitude: 0, longitude: 0, zoom: 1);

            // when
            List<VisibleTile> visibleTiles = ScreenProjection.GetVisibleTiles(mapState, CreateTileCapabilities());

            // then
            visibleTiles.Should().HaveCount(8);
            visibleTiles.All(tile => tile.Coordinate.X is 0 or 1).Should().BeTrue();
            visibleTiles.All(tile => tile.Coordinate.Y is 0 or 1).Should().BeTrue();
        }

        [Fact]
        public void ShouldScaleTilesOfHighestZoomWhenCameraIsCloser()
        {
            // given
            MapState mapState = CreateMapState(latitude: 0, longitude: 0, zoom: 21);

            // when
            List<VisibleTile> visibleTiles = ScreenProjection.GetVisibleTiles(mapState, CreateTileCapabilities());

            // then
            visibleTiles.Should().HaveCount(4);
            visibleTiles.All(tile => tile.Coordinate.Zoom == 19 && tile.Size == 1024).Should().BeTrue();
        }

        [Fact]
        public void ShouldGetNoTilesBelowLowestZoom()
        {
            // given
            MapState mapState = CreateMapState(latitude: 0, longitude: 0, zoom: 1);
            TileCapabilities tileCapabilities = CreateTileCapabilities();
            tileCapabilities.MinimumZoom = 5;

            // when
            List<VisibleTile> visibleTiles = ScreenProjection.GetVisibleTiles(mapState, tileCapabilities);

            // then
            visibleTiles.Should().BeEmpty();
        }

        [Fact]
        public void ShouldUseLowerZoomForLargerTiles()
        {
            // given
            MapState mapState = CreateMapState(latitude: 0, longitude: 0, zoom: 5);
            TileCapabilities tileCapabilities = CreateTileCapabilities();
            tileCapabilities.TileSize = 512;

            // when
            List<VisibleTile> visibleTiles = ScreenProjection.GetVisibleTiles(mapState, tileCapabilities);

            // then
            visibleTiles.All(tile => tile.Coordinate.Zoom == 4 && tile.Size == 512).Should().BeTrue();
        }

        [Fact]
        public void ShouldMoveMapWithPan()
        {
            // given
            MapState mapState = CreateMapState(latitude: 10, longitude: 20, zoom: 6);
            Coordinate trackedCoordinate = mapState.Camera.Center;

            // when
            mapState.Camera.Center = ScreenProjection.GetPannedCenter(mapState, deltaX: 30, deltaY: -50);

            // then
            ScreenPoint screenPoint = ScreenProjection.GetScreenPoints(mapState, [trackedCoordinate]).Single();
            screenPoint.X.Should().BeApproximately(430, Precision);
            screenPoint.Y.Should().BeApproximately(250, Precision);
        }

        [Fact]
        public void ShouldKeepCoordinateUnderPointWhenZooming()
        {
            // given
            MapState mapState = CreateMapState(latitude: 10, longitude: 20, zoom: 6);
            var inputPoint = new ScreenPoint(X: 650, Y: 120);
            Coordinate trackedCoordinate = ScreenProjection.GetCoordinate(mapState, inputPoint);

            // when
            Coordinate center = ScreenProjection.GetZoomedCenter(mapState, inputPoint, zoom: 7.5);

            // then
            mapState.Camera.Center = center;
            mapState.Camera.Zoom = 7.5;
            ScreenPoint screenPoint = ScreenProjection.GetScreenPoints(mapState, [trackedCoordinate]).Single();
            screenPoint.X.Should().BeApproximately(650, Precision);
            screenPoint.Y.Should().BeApproximately(120, Precision);
        }

        [Theory]
        [InlineData(90, -100, 0)]
        [InlineData(180, 0, 100)]
        [InlineData(270, 100, 0)]
        public void ShouldTurnMapAgainstBearing(double bearing, double expectedDeltaX, double expectedDeltaY)
        {
            // given
            MapState mapState = CreateMapState(latitude: 10, longitude: 20, zoom: 6);
            Coordinate northCoordinate = ScreenProjection.GetCoordinate(mapState, new ScreenPoint(X: 400, Y: 200));
            mapState.Camera.Bearing = bearing;

            // when
            ScreenPoint[] screenPoints = ScreenProjection.GetScreenPoints(mapState, [northCoordinate]);

            // then
            screenPoints.Single().X.Should().BeApproximately(400 + expectedDeltaX, Precision);
            screenPoints.Single().Y.Should().BeApproximately(300 + expectedDeltaY, Precision);
        }

        [Fact]
        public void ShouldGetCoordinateThatProjectsBackToSamePointOfTurnedMap()
        {
            // given
            MapState mapState = CreateMapState(latitude: 51.5, longitude: -0.1, zoom: 9.6, bearing: 33);

            // when
            Coordinate coordinate = ScreenProjection.GetCoordinate(mapState, new ScreenPoint(X: 123.4, Y: 567.8));
            ScreenPoint[] screenPoints = ScreenProjection.GetScreenPoints(mapState, [coordinate]);

            // then
            screenPoints.Single().X.Should().BeApproximately(123.4, Precision);
            screenPoints.Single().Y.Should().BeApproximately(567.8, Precision);
        }

        [Fact]
        public void ShouldGetOffsetOfEveryWorldOnTurnedScreen()
        {
            // given
            MapState mapState = CreateMapState(latitude: 0, longitude: 180, zoom: 5, bearing: 90);

            // when
            ScreenPoint[] worldOffsets = ScreenProjection.GetWorldOffsets(mapState);

            // then
            worldOffsets.Should().HaveCount(2);
            worldOffsets[0].Should().Be(new ScreenPoint(X: 0, Y: 0));
            worldOffsets[1].X.Should().BeApproximately(0, Precision);
            worldOffsets[1].Y.Should().BeApproximately(-8192, Precision);
        }

        [Fact]
        public void ShouldGetOnlyTilesThatTurnedViewportShows()
        {
            // given
            MapState mapState = CreateMapState(latitude: 0, longitude: 0, zoom: 5, bearing: 45);

            // The corners of the screen, and two corners of the box around it, on the map with north up.
            ScreenPoint[] shownPoints = [new(329, -194), new(894, 371), new(471, 794), new(-94, 229)];
            ScreenPoint[] hiddenPoints = [new(894, -194), new(-94, 794)];

            // when
            List<VisibleTile> visibleTiles = ScreenProjection.GetVisibleTiles(mapState, CreateTileCapabilities());

            // then
            shownPoints.Should().OnlyContain(point => visibleTiles.Exists(tile => IsInTile(tile, point)));
            hiddenPoints.Should().OnlyContain(point => !visibleTiles.Exists(tile => IsInTile(tile, point)));
        }

        [Fact]
        public void ShouldMoveTurnedMapWithPan()
        {
            // given
            MapState mapState = CreateMapState(latitude: 10, longitude: 20, zoom: 6, bearing: 70);
            Coordinate trackedCoordinate = mapState.Camera.Center;

            // when
            mapState.Camera.Center = ScreenProjection.GetPannedCenter(mapState, deltaX: 30, deltaY: -50);

            // then
            ScreenPoint screenPoint = ScreenProjection.GetScreenPoints(mapState, [trackedCoordinate]).Single();
            screenPoint.X.Should().BeApproximately(430, Precision);
            screenPoint.Y.Should().BeApproximately(250, Precision);
        }

        [Fact]
        public void ShouldKeepCoordinateUnderPointWhenZoomingTurnedMap()
        {
            // given
            MapState mapState = CreateMapState(latitude: 10, longitude: 20, zoom: 6, bearing: 70);
            var inputPoint = new ScreenPoint(X: 650, Y: 120);
            Coordinate trackedCoordinate = ScreenProjection.GetCoordinate(mapState, inputPoint);

            // when
            Coordinate center = ScreenProjection.GetZoomedCenter(mapState, inputPoint, zoom: 7.5);

            // then
            mapState.Camera.Center = center;
            mapState.Camera.Zoom = 7.5;
            ScreenPoint screenPoint = ScreenProjection.GetScreenPoints(mapState, [trackedCoordinate]).Single();
            screenPoint.X.Should().BeApproximately(650, Precision);
            screenPoint.Y.Should().BeApproximately(120, Precision);
        }

        [Fact]
        public void ShouldKeepCoordinateUnderPointWhenTurning()
        {
            // given
            MapState mapState = CreateMapState(latitude: 10, longitude: 20, zoom: 6, bearing: 70);
            var inputPoint = new ScreenPoint(X: 650, Y: 120);
            Coordinate trackedCoordinate = ScreenProjection.GetCoordinate(mapState, inputPoint);

            // when
            Coordinate center = ScreenProjection.GetTurnedCenter(mapState, inputPoint, bearing: 95);

            // then
            mapState.Camera.Center = center;
            mapState.Camera.Bearing = 95;
            ScreenPoint screenPoint = ScreenProjection.GetScreenPoints(mapState, [trackedCoordinate]).Single();
            screenPoint.X.Should().BeApproximately(650, Precision);
            screenPoint.Y.Should().BeApproximately(120, Precision);
        }

        private static bool IsInTile(VisibleTile visibleTile, ScreenPoint screenPoint)
        {
            return screenPoint.X >= visibleTile.Left && screenPoint.X < visibleTile.Left + visibleTile.Size
                && screenPoint.Y >= visibleTile.Top && screenPoint.Y < visibleTile.Top + visibleTile.Size;
        }

        private static MapState CreateMapState(
            double latitude,
            double longitude,
            double zoom,
            double bearing = 0)
        {
            return new MapState
            {
                Camera = new MapCamera
                {
                    Center = new Coordinate { Latitude = latitude, Longitude = longitude },
                    Zoom = zoom,
                    Bearing = bearing
                },
                Viewport = new MapViewport { Width = 800, Height = 600, PixelRatio = 1 }
            };
        }

        private static TileCapabilities CreateTileCapabilities() =>
            new TileCapabilities { MaximumZoom = 19, TileSize = 256 };
    }
}
