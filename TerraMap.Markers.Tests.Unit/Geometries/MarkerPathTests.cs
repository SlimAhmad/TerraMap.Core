// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using FluentAssertions;
using TerraMap.Abstractions.Geometries;
using TerraMap.Markers.Geometries;

namespace TerraMap.Markers.Tests.Unit.Geometries
{
    public class MarkerPathTests
    {
        [Theory]
        [InlineData(6.5, 3.4, 6.6, 3.4, 0)]
        [InlineData(6.5, 3.4, 6.5, 3.5, 90)]
        [InlineData(6.5, 3.4, 6.4, 3.4, 180)]
        [InlineData(6.5, 3.4, 6.5, 3.3, 270)]
        [InlineData(0, 179.9, 0, -179.9, 90)]
        public void ShouldGetBearing(
            double startLatitude,
            double startLongitude,
            double endLatitude,
            double endLongitude,
            double expectedBearing)
        {
            // when
            double actualBearing = MarkerPath.GetBearing(
                CreateCoordinate(startLatitude, startLongitude),
                CreateCoordinate(endLatitude, endLongitude));

            // then
            actualBearing.Should().BeApproximately(expectedBearing, precision: 0.001);
        }

        [Fact]
        public void ShouldGetDistanceInMeters()
        {
            // when
            double actualDistance = MarkerPath.GetDistanceInMeters(
                CreateCoordinate(latitude: 60, longitude: 3),
                CreateCoordinate(latitude: 60, longitude: 3.001));

            // then
            actualDistance.Should().BeApproximately(55.6, precision: 0.1);
        }

        [Fact]
        public void ShouldGetCoordinateAcrossDateLine()
        {
            // when
            Coordinate actualCoordinate = MarkerPath.GetCoordinate(
                CreateCoordinate(latitude: 0, longitude: 179),
                CreateCoordinate(latitude: 4, longitude: -179),
                fraction: 0.75);

            // then
            actualCoordinate.Latitude.Should().BeApproximately(3, precision: 0.001);
            actualCoordinate.Longitude.Should().BeApproximately(-179.5, precision: 0.001);
        }

        [Theory]
        [InlineData(350, 20, 0, 350)]
        [InlineData(350, 20, 0.1, 359)]
        [InlineData(350, 20, 0.5, 380)]
        [InlineData(20, 350, 1, -10)]
        public void ShouldTurnTheShortWay(
            double startRotation,
            double endRotation,
            double fraction,
            double expectedRotation)
        {
            // when
            double actualRotation = MarkerPath.GetRotation(startRotation, endRotation, fraction);

            // then
            actualRotation.Should().BeApproximately(expectedRotation, precision: 0.001);
        }

        private static Coordinate CreateCoordinate(double latitude, double longitude) =>
            new Coordinate { Latitude = latitude, Longitude = longitude };
    }
}
