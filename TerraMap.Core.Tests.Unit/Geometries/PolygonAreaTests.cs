// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using FluentAssertions;
using TerraMap.Abstractions.Geometries;
using TerraMap.Core.Geometries;

namespace TerraMap.Core.Tests.Unit.Geometries
{
    public class PolygonAreaTests
    {
        private static List<Coordinate> CreateBox(double south, double west, double north, double east)
        {
            return new List<Coordinate>
            {
                new Coordinate { Latitude = south, Longitude = west },
                new Coordinate { Latitude = south, Longitude = east },
                new Coordinate { Latitude = north, Longitude = east },
                new Coordinate { Latitude = north, Longitude = west }
            };
        }

        [Theory]
        [InlineData(1, 1, true)]
        [InlineData(5, 5, false)]
        [InlineData(11, 5, false)]
        [InlineData(5, -1, false)]
        [InlineData(1, 361, true)]
        public void ShouldCheckIfPolygonContainsCoordinate(
            double latitude, double longitude, bool expectedResult)
        {
            // given
            var inputPolygon = new Polygon
            {
                OuterRing = CreateBox(south: 0, west: 0, north: 10, east: 10),
                Holes = [CreateBox(south: 4, west: 4, north: 6, east: 6)]
            };

            var inputCoordinate = new Coordinate { Latitude = latitude, Longitude = longitude };

            // when
            bool actualResult = PolygonArea.Contains(inputPolygon, inputCoordinate);

            // then
            actualResult.Should().Be(expectedResult);
        }

        [Theory]
        [InlineData(5, 175, true)]
        [InlineData(5, -175, true)]
        [InlineData(5, 180, true)]
        [InlineData(5, 0, false)]
        [InlineData(5, 165, false)]
        public void ShouldCheckIfPolygonAcrossAntimeridianContainsCoordinate(
            double latitude, double longitude, bool expectedResult)
        {
            // given
            var inputPolygon = new Polygon
            {
                OuterRing = CreateBox(south: 0, west: 170, north: 10, east: -170),
                Holes = null
            };

            var inputCoordinate = new Coordinate { Latitude = latitude, Longitude = longitude };

            // when
            bool actualResult = PolygonArea.Contains(inputPolygon, inputCoordinate);

            // then
            actualResult.Should().Be(expectedResult);
        }

        [Theory]
        [InlineData(1, 1, 0)]
        [InlineData(5, 10.001, 110.9)]
        [InlineData(5, -0.001, 110.9)]
        [InlineData(10.001, 5, 111.3)]
        [InlineData(10.003, 10.004, 551.2)]
        [InlineData(5, 4.002, 221.8)]
        [InlineData(5, 370.001, 110.9)]
        public void ShouldGetDistanceToPolygon(double latitude, double longitude, double expectedDistance)
        {
            // given
            var inputPolygon = new Polygon
            {
                OuterRing = CreateBox(south: 0, west: 0, north: 10, east: 10),
                Holes = [CreateBox(south: 4, west: 4, north: 6, east: 6)]
            };

            var inputCoordinate = new Coordinate { Latitude = latitude, Longitude = longitude };

            // when
            double actualDistance = PolygonArea.GetDistanceInMeters(inputPolygon, inputCoordinate);

            // then
            actualDistance.Should().BeApproximately(expectedDistance, precision: 0.1);
        }

        [Theory]
        [InlineData(5, 180, 0)]
        [InlineData(5, -169.999, 110.9)]
        [InlineData(5, 169.999, 110.9)]
        [InlineData(10.001, 180, 111.3)]
        [InlineData(10.001, -179.99, 111.3)]
        public void ShouldGetDistanceToPolygonAcrossAntimeridian(
            double latitude, double longitude, double expectedDistance)
        {
            // given
            var inputPolygon = new Polygon
            {
                OuterRing = CreateBox(south: 0, west: 170, north: 10, east: -170),
                Holes = null
            };

            var inputCoordinate = new Coordinate { Latitude = latitude, Longitude = longitude };

            // when
            double actualDistance = PolygonArea.GetDistanceInMeters(inputPolygon, inputCoordinate);

            // then
            actualDistance.Should().BeApproximately(expectedDistance, precision: 0.1);
        }
    }
}
