// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using FluentAssertions;
using TerraMap.Abstractions.Geometries;
using TerraMap.Navigation.Geometries;
using TerraMap.Navigation.Models.Brokers.Geometries;

namespace TerraMap.Navigation.Tests.Unit.Geometries
{
    public class RouteLineTests
    {
        // One degree along the equator or a meridian.
        private const double DegreeInMeters = 111195.08;

        [Fact]
        public void ShouldGetLengthInMeters()
        {
            // given
            List<Coordinate> coordinates = CreateCorner();

            // when
            double actualLength = RouteLine.GetLengthInMeters(coordinates);

            // then
            actualLength.Should().BeApproximately(0.02 * DegreeInMeters, precision: 0.1);
        }

        [Fact]
        public void ShouldGetPosition()
        {
            // given
            var coordinate = new Coordinate { Latitude = 0.001, Longitude = 0.005 };

            // when
            RoutePosition actualPosition = RouteLine.GetPosition(
                CreateCorner(),
                coordinate,
                minimumDistanceInMeters: 0,
                maximumDistanceInMeters: double.MaxValue);

            // then
            actualPosition.Coordinate.Latitude.Should().BeApproximately(0, precision: 1e-9);
            actualPosition.Coordinate.Longitude.Should().BeApproximately(0.005, precision: 1e-6);

            actualPosition.DistanceFromStartInMeters.Should()
                .BeApproximately(0.005 * DegreeInMeters, precision: 0.1);

            actualPosition.DistanceFromRouteInMeters.Should()
                .BeApproximately(0.001 * DegreeInMeters, precision: 0.1);
        }

        [Fact]
        public void ShouldGetPositionOnTheWayBackIfTravellerHasTurned()
        {
            // given
            var turnCoordinate = new Coordinate { Latitude = 0, Longitude = 0.01 };
            var startCoordinate = new Coordinate { Latitude = 0, Longitude = 0 };
            List<Coordinate> coordinates = [startCoordinate, turnCoordinate, startCoordinate];
            var coordinate = new Coordinate { Latitude = 0, Longitude = 0.004 };

            // when
            RoutePosition actualPosition = RouteLine.GetPosition(
                coordinates,
                coordinate,
                minimumDistanceInMeters: 0.0101 * DegreeInMeters,
                maximumDistanceInMeters: double.MaxValue);

            // then
            actualPosition.DistanceFromStartInMeters.Should()
                .BeApproximately(0.016 * DegreeInMeters, precision: 0.1);
        }

        [Fact]
        public void ShouldGetPositionAcrossTheDateLine()
        {
            // given
            List<Coordinate> coordinates =
            [
                new Coordinate { Latitude = 0, Longitude = 179.99 },
                new Coordinate { Latitude = 0, Longitude = -179.99 }
            ];

            var coordinate = new Coordinate { Latitude = 0, Longitude = -179.995 };

            // when
            RoutePosition actualPosition = RouteLine.GetPosition(
                coordinates,
                coordinate,
                minimumDistanceInMeters: 0,
                maximumDistanceInMeters: double.MaxValue);

            // then
            actualPosition.Coordinate.Longitude.Should().BeApproximately(-179.995, precision: 1e-6);

            actualPosition.DistanceFromStartInMeters.Should()
                .BeApproximately(0.015 * DegreeInMeters, precision: 0.1);
        }

        private static List<Coordinate> CreateCorner()
        {
            return
            [
                new Coordinate { Latitude = 0, Longitude = 0 },
                new Coordinate { Latitude = 0, Longitude = 0.01 },
                new Coordinate { Latitude = 0.01, Longitude = 0.01 }
            ];
        }
    }
}
