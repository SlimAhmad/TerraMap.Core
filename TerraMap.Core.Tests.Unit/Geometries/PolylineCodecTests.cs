// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using FluentAssertions;
using TerraMap.Abstractions.Geometries;
using TerraMap.Core.Geometries;

namespace TerraMap.Core.Tests.Unit.Geometries
{
    public class PolylineCodecTests
    {
        private const string KnownPolyline = "_p~iF~ps|U_ulLnnqC_mqNvxq`@";

        private static List<Coordinate> CreateKnownCoordinates()
        {
            return new List<Coordinate>
            {
                new Coordinate { Latitude = 38.5, Longitude = -120.2 },
                new Coordinate { Latitude = 40.7, Longitude = -120.95 },
                new Coordinate { Latitude = 43.252, Longitude = -126.453 }
            };
        }

        [Fact]
        public void ShouldEncodeCoordinates()
        {
            // given
            List<Coordinate> inputCoordinates = CreateKnownCoordinates();

            // when
            string actualPolyline = PolylineCodec.Encode(inputCoordinates, precision: 5);

            // then
            actualPolyline.Should().Be(KnownPolyline);
        }

        [Fact]
        public void ShouldDecodePolyline()
        {
            // given
            List<Coordinate> expectedCoordinates = CreateKnownCoordinates();

            // when
            List<Coordinate> actualCoordinates = PolylineCodec.Decode(KnownPolyline, precision: 5);

            // then
            actualCoordinates.Should().BeEquivalentTo(
                expectedCoordinates,
                options => options.WithStrictOrdering());
        }

        [Theory]
        [InlineData(5)]
        [InlineData(6)]
        public void ShouldDecodeEncodedCoordinatesAtWorldEdges(int precision)
        {
            // given
            var expectedCoordinates = new List<Coordinate>
            {
                new Coordinate { Latitude = -90, Longitude = -180 },
                new Coordinate { Latitude = 90, Longitude = 180 },
                new Coordinate { Latitude = 0.12345, Longitude = -0.00001 }
            };

            // when
            string polyline = PolylineCodec.Encode(expectedCoordinates, precision);
            List<Coordinate> actualCoordinates = PolylineCodec.Decode(polyline, precision);

            // then
            actualCoordinates.Should().BeEquivalentTo(
                expectedCoordinates,
                options => options.WithStrictOrdering());
        }

        [Theory]
        [InlineData("_p~iF")]
        [InlineData("_p~iF~ps|")]
        [InlineData("_p~iF ps|U")]
        [InlineData("~~~~~~~~~~~~~~~~~~~~")]
        public void ShouldRejectMalformedPolyline(string malformedPolyline)
        {
            // given . when
            Action decodeAction = () => PolylineCodec.Decode(malformedPolyline, precision: 5);

            // then
            decodeAction.Should().Throw<FormatException>();
        }
    }
}
