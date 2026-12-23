// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using TerraMap.Abstractions.Geometries;
using TerraMap.Markers.Geometries;

namespace TerraMap.Markers.Tests.Unit.Geometries
{
    public class RoutePathTests
    {
        /// <summary>
        /// The length of 0.01 degrees at the equator.
        /// </summary>
        private const double SegmentLengthInMeters = 1111.95;

        /// <summary>
        /// The route goes east and then north. Its second place is there twice.
        /// </summary>
        private static readonly List<Coordinate> route =
        [
            CreateCoordinate(latitude: 0, longitude: 0),
            CreateCoordinate(latitude: 0, longitude: 0.01),
            CreateCoordinate(latitude: 0, longitude: 0.01),
            CreateCoordinate(latitude: 0.01, longitude: 0.01)
        ];

        [Fact]
        public void ShouldGetLengthInMeters()
        {
            // when
            double actualLength = RoutePath.GetLengthInMeters(route);

            // then
            actualLength.Should().BeApproximately(SegmentLengthInMeters * 2, precision: 0.1);
        }

        [Theory]
        [InlineData(0.001, 0.005, 0, 10000, 0.5, 0.1)]
        [InlineData(0.005, 0.012, 0, 10000, 1.5, 0.2)]
        [InlineData(0, -0.001, 0, 10000, 0, 0.1)]
        [InlineData(0.011, 0.01, 0, 10000, 2, 0.1)]
        [InlineData(0, 0.002, 555.975, 10000, 0.5, 0.3)]
        [InlineData(0, 0.01, 0, 555.975, 0.5, 0.5)]
        public void ShouldGetPosition(
            double latitude,
            double longitude,
            double minimumDistance,
            double maximumDistance,
            double expectedSegmentCount,
            double expectedDeviationInSegments)
        {
            // when
            RoutePosition actualRoutePosition = RoutePath.GetPosition(
                route,
                CreateCoordinate(latitude, longitude),
                minimumDistance,
                maximumDistance);

            // then
            actualRoutePosition.DistanceInMeters.Should().BeApproximately(
                expectedSegmentCount * SegmentLengthInMeters,
                precision: 0.1);

            actualRoutePosition.DeviationInMeters.Should().BeApproximately(
                expectedDeviationInSegments * SegmentLengthInMeters,
                precision: 0.1);
        }

        [Fact]
        public void ShouldGetPositionAtEveryPlaceOfRoute()
        {
            // given
            List<Coordinate> winding = Enumerable.Range(start: 0, count: 200)
                .Select(index => CreateCoordinate(
                    latitude: 6.5 + Math.Sin(index) * 0.001,
                    longitude: 3.3 + index * 0.0007))
                        .ToList();

            for (int index = 1; index < winding.Count; index++)
            {
                double distance = RoutePath.GetLengthInMeters(winding.Take(index + 1).ToList());

                // when
                RoutePosition actualRoutePosition = RoutePath.GetPosition(
                    winding,
                    winding[index],
                    minimumDistance: distance,
                    maximumDistance: distance + 500);

                // then
                actualRoutePosition.DistanceInMeters.Should().BeApproximately(distance, precision: 0.001);
                actualRoutePosition.DeviationInMeters.Should().BeApproximately(expectedValue: 0, precision: 0.001);
            }
        }

        [Fact]
        public void ShouldGetRemainingCoordinates()
        {
            // when
            List<Coordinate> actualCoordinates = RoutePath.GetRemainingCoordinates(route, fraction: 0.75);

            // then
            actualCoordinates.Should().HaveCount(2);
            actualCoordinates[0].Latitude.Should().BeApproximately(expectedValue: 0.005, precision: 0.000001);
            actualCoordinates[0].Longitude.Should().BeApproximately(expectedValue: 0.01, precision: 0.000001);
            actualCoordinates[1].Should().BeEquivalentTo(route[3]);
        }

        [Fact]
        public void ShouldGetWholeRouteAndEndOfRoute()
        {
            // when
            List<Coordinate> wholeRoute = RoutePath.GetRemainingCoordinates(route, fraction: 0);
            List<Coordinate> endOfRoute = RoutePath.GetRemainingCoordinates(route, fraction: 1);

            // then
            wholeRoute.Should().BeEquivalentTo(route);
            endOfRoute.Should().BeEquivalentTo([route[3], route[3]]);
        }

        private static Coordinate CreateCoordinate(double latitude, double longitude) =>
            new Coordinate { Latitude = latitude, Longitude = longitude };
    }
}
