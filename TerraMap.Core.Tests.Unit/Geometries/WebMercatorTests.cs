// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Geometries;
using Tynamix.ObjectFiller;

namespace TerraMap.Core.Tests.Unit.Geometries
{
    public class WebMercatorTests
    {
        private const int TileSize = 256;

        private static Coordinate CreateCoordinate(double latitude, double longitude) =>
            new Coordinate { Latitude = latitude, Longitude = longitude };

        private static double GetRandomDouble(int minimum, int maximum) =>
            new DoubleRange(minimum, maximum).GetValue();

        [Theory]
        [InlineData(0, 0, 0, 128, 128)]
        [InlineData(0, 0, 1, 256, 256)]
        [InlineData(0, -180, 0, 0, 128)]
        [InlineData(90, 180, 0, 256, 0)]
        [InlineData(-90, 0, 0, 128, 256)]
        public void ShouldProjectCoordinate(
            double latitude, double longitude, double zoom, double expectedX, double expectedY)
        {
            // given
            Coordinate inputCoordinate = CreateCoordinate(latitude, longitude);

            // when
            WorldPoint actualWorldPoint = WebMercator.Project(inputCoordinate, zoom, TileSize);

            // then
            actualWorldPoint.X.Should().BeApproximately(expectedX, precision: 1e-6);
            actualWorldPoint.Y.Should().BeApproximately(expectedY, precision: 1e-6);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(12.5)]
        [InlineData(30)]
        public void ShouldUnprojectProjectedCoordinate(double zoom)
        {
            // given
            Coordinate expectedCoordinate = CreateCoordinate(
                latitude: GetRandomDouble(minimum: -85, maximum: 85),
                longitude: GetRandomDouble(minimum: -180, maximum: 180));

            WorldPoint worldPoint = WebMercator.Project(expectedCoordinate, zoom, TileSize);

            // when
            Coordinate actualCoordinate = WebMercator.Unproject(worldPoint, zoom, TileSize);

            // then
            actualCoordinate.Latitude.Should().BeApproximately(expectedCoordinate.Latitude, precision: 1e-9);
            actualCoordinate.Longitude.Should().BeApproximately(expectedCoordinate.Longitude, precision: 1e-9);
        }

        [Theory]
        [InlineData(51.5074, -0.1278, 10, 511, 340)]
        [InlineData(-90, 180, 1, 1, 1)]
        [InlineData(90, -180, 30, 0, 0)]
        [InlineData(-90, 180, 30, 1073741823, 1073741823)]
        public void ShouldGetTileCoordinate(
            double latitude, double longitude, int zoom, long expectedX, long expectedY)
        {
            // given
            Coordinate inputCoordinate = CreateCoordinate(latitude, longitude);
            var expectedTileCoordinate = new TileCoordinate { Zoom = zoom, X = expectedX, Y = expectedY };

            // when
            TileCoordinate actualTileCoordinate = WebMercator.GetTileCoordinate(inputCoordinate, zoom);

            // then
            actualTileCoordinate.Should().BeEquivalentTo(expectedTileCoordinate);
        }

        [Fact]
        public void ShouldGetTileBounds()
        {
            // given
            var inputTileCoordinate = new TileCoordinate { Zoom = 1, X = 1, Y = 0 };

            // when
            CoordinateBounds actualBounds = WebMercator.GetTileBounds(inputTileCoordinate);

            // then
            actualBounds.South.Should().BeApproximately(0, precision: 1e-9);
            actualBounds.West.Should().BeApproximately(0, precision: 1e-9);
            actualBounds.North.Should().BeApproximately(WebMercator.MaximumLatitude, precision: 1e-9);
            actualBounds.East.Should().BeApproximately(180, precision: 1e-9);
        }

        [Fact]
        public void ShouldGetTileCoordinatesWithinTileMatrix()
        {
            // given
            var worldBounds = new CoordinateBounds { South = -90, West = -180, North = 90, East = 180 };

            // when
            List<TileCoordinate> actualTileCoordinates =
                WebMercator.GetTileCoordinates(worldBounds, zoom: 2).ToList();

            // then
            actualTileCoordinates.Should().HaveCount(16);
            actualTileCoordinates.Should().OnlyContain(tile => tile.X >= 0 && tile.X <= 3);
            actualTileCoordinates.Should().OnlyContain(tile => tile.Y >= 0 && tile.Y <= 3);
        }

        [Fact]
        public void ShouldGetTileCoordinatesAcrossAntimeridian()
        {
            // given
            var inputBounds = new CoordinateBounds { South = 1, West = 170, North = 10, East = -170 };

            // when
            IEnumerable<TileCoordinate> actualTileCoordinates =
                WebMercator.GetTileCoordinates(inputBounds, zoom: 2);

            // then
            actualTileCoordinates.Select(tile => tile.X).Should().Equal(3, 0);
            actualTileCoordinates.Should().OnlyContain(tile => tile.Y == 1);
        }

        [Fact]
        public void ShouldNotRepeatTilesWhenBoundsWrapAroundTheWorld()
        {
            // given
            var inputBounds = new CoordinateBounds { South = 1, West = 10, North = 10, East = 5 };

            // when
            IEnumerable<TileCoordinate> actualTileCoordinates =
                WebMercator.GetTileCoordinates(inputBounds, zoom: 2);

            // then
            actualTileCoordinates.Select(tile => tile.X).Should().Equal(2, 3, 0, 1);
        }

        [Theory]
        [InlineData(0, 0, 156543.03392804097)]
        [InlineData(60, 0, 78271.516964020485)]
        [InlineData(0, 1, 78271.516964020485)]
        public void ShouldGetGroundResolution(double latitude, double zoom, double expectedResolution)
        {
            // given . when
            double actualResolution = WebMercator.GetGroundResolution(latitude, zoom, TileSize);

            // then
            actualResolution.Should().BeApproximately(expectedResolution, precision: 1e-6);
        }
    }
}
