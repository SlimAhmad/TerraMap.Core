// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using FluentAssertions;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using Xunit;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Brokers.Mapboxes
{
    public class MapboxTracepointAlignerTests
    {
        [Fact]
        public void ShouldAlignTracepointsWithAllPositions()
        {
            // given
            string coordinates = "3.4,6.4;3.401,6.4;3.402,6.4";
            MapboxTracepoint firstTracepoint = CreateTracepoint(longitude: 3.40001);
            MapboxTracepoint secondTracepoint = CreateTracepoint(longitude: 3.40101);
            MapboxTracepoint thirdTracepoint = CreateTracepoint(longitude: 3.40201);

            // when
            List<MapboxTracepoint> actualTracepoints = MapboxTracepointAligner.AlignTracepoints(
                coordinates,
                matchedTracepoints: [firstTracepoint, secondTracepoint, thirdTracepoint]);

            // then
            actualTracepoints.Should().Equal(firstTracepoint, secondTracepoint, thirdTracepoint);
        }

        [Fact]
        public void ShouldAlignTracepointsWithClosestPositionsIfSomeAreLeftOut()
        {
            // given
            string coordinates = "3.4,6.4;3.401,6.5;3.402,6.4;3.403,6.4;3.404,6.5";
            MapboxTracepoint firstTracepoint = CreateTracepoint(longitude: 3.40001);
            MapboxTracepoint thirdTracepoint = CreateTracepoint(longitude: 3.40201);
            MapboxTracepoint fourthTracepoint = CreateTracepoint(longitude: 3.40299);

            // when
            List<MapboxTracepoint> actualTracepoints = MapboxTracepointAligner.AlignTracepoints(
                coordinates,
                matchedTracepoints: [firstTracepoint, thirdTracepoint, fourthTracepoint]);

            // then
            actualTracepoints.Should().Equal(
                firstTracepoint,
                null,
                thirdTracepoint,
                fourthTracepoint,
                null);
        }

        [Fact]
        public void ShouldKeepOrderOfTracepointsIfTraceTurnsBack()
        {
            // given
            string coordinates = "3.4,6.4;3.401,6.4;3.4,6.4";
            MapboxTracepoint farTracepoint = CreateTracepoint(longitude: 3.401);
            MapboxTracepoint returnTracepoint = CreateTracepoint(longitude: 3.4);

            // when
            List<MapboxTracepoint> actualTracepoints = MapboxTracepointAligner.AlignTracepoints(
                coordinates,
                matchedTracepoints: [farTracepoint, returnTracepoint]);

            // then
            actualTracepoints.Should().Equal(null, farTracepoint, returnTracepoint);
        }

        private static MapboxTracepoint CreateTracepoint(double longitude) =>
            new MapboxTracepoint { Location = [longitude, 6.4] };
    }
}
