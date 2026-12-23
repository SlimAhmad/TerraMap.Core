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

        private static MapState CreateMapState(double latitude, double longitude, double zoom)
        {
            return new MapState
            {
                Camera = new MapCamera
                {
                    Center = new Coordinate { Latitude = latitude, Longitude = longitude },
                    Zoom = zoom
                },
                Viewport = new MapViewport { Width = 800, Height = 600, PixelRatio = 1 }
            };
        }

        private static TileCapabilities CreateTileCapabilities() =>
            new TileCapabilities { MaximumZoom = 19, TileSize = 256 };
    }
}
