// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using FluentAssertions;
using TerraMap.Abstractions.Geometries;
using TerraMap.Core.Geometries;

namespace TerraMap.Core.Tests.Unit.Geometries
{
    public class GreatCircleTests
    {
        private static Coordinate CreateCoordinate(double latitude, double longitude) =>
            new Coordinate { Latitude = latitude, Longitude = longitude };

        [Theory]
        [InlineData(0, 0, 0, 0, 0)]
        [InlineData(0, 0, 0, 90, 10018754.171394622)]
        [InlineData(0, 0, 0, 180, 20037508.342789244)]
        [InlineData(0, 179, 0, -179, 222638.98158654713)]
        [InlineData(90, 0, -90, 0, 20037508.342789244)]
        public void ShouldGetDistanceInMeters(
            double startLatitude,
            double startLongitude,
            double endLatitude,
            double endLongitude,
            double expectedDistance)
        {
            // given
            Coordinate startCoordinate = CreateCoordinate(startLatitude, startLongitude);
            Coordinate endCoordinate = CreateCoordinate(endLatitude, endLongitude);

            // when
            double actualDistance = GreatCircle.GetDistanceInMeters(startCoordinate, endCoordinate);

            // then
            actualDistance.Should().BeApproximately(expectedDistance, precision: 1e-3);
        }

        [Theory]
        [InlineData(0, 0, 10, 0, 0)]
        [InlineData(0, 0, 0, 10, 90)]
        [InlineData(10, 0, 0, 0, 180)]
        [InlineData(0, 10, 0, 0, 270)]
        [InlineData(0, 179, 0, -179, 90)]
        public void ShouldGetBearingInDegrees(
            double startLatitude,
            double startLongitude,
            double endLatitude,
            double endLongitude,
            double expectedBearing)
        {
            // given
            Coordinate startCoordinate = CreateCoordinate(startLatitude, startLongitude);
            Coordinate endCoordinate = CreateCoordinate(endLatitude, endLongitude);

            // when
            double actualBearing = GreatCircle.GetBearingInDegrees(startCoordinate, endCoordinate);

            // then
            actualBearing.Should().BeApproximately(expectedBearing, precision: 1e-9);
        }
    }
}
