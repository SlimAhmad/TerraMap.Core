// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using FluentAssertions;
using TerraMap.Rendering.Raster.Geometries;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Skia.Models.Renderers;

namespace TerraMap.Rendering.Raster.Tests.Unit.Geometries
{
    public partial class ScreenHitTestTests
    {
        private static readonly ScreenPoint[] square =
            [new ScreenPoint(0, 0), new ScreenPoint(10, 0), new ScreenPoint(10, 10), new ScreenPoint(0, 10)];

        private static readonly ScreenPoint[] hole =
            [new ScreenPoint(4, 4), new ScreenPoint(6, 4), new ScreenPoint(6, 6), new ScreenPoint(4, 6)];

        [Fact]
        public void ShouldGetDistance()
        {
            // when
            double actualDistance = ScreenHitTest.GetDistance(new ScreenPoint(1, 1), new ScreenPoint(4, 5));

            // then
            actualDistance.Should().Be(5);
        }

        [Theory]
        [InlineData(5, 3, 3)]
        [InlineData(-3, 4, 5)]
        [InlineData(13, 6, 3)]
        public void ShouldGetDistanceToLine(double x, double y, double expectedDistance)
        {
            // given
            ScreenPoint[] linePoints =
                [new ScreenPoint(0, 0), new ScreenPoint(10, 0), new ScreenPoint(10, 0), new ScreenPoint(10, 10)];

            // when
            double actualDistance = ScreenHitTest.GetDistanceToLine(new ScreenPoint(x, y), linePoints);

            // then
            actualDistance.Should().BeApproximately(expectedDistance, precision: 0.000001);
        }

        [Theory]
        [InlineData(2, 2, true)]
        [InlineData(5, 5, false)]
        [InlineData(12, 5, false)]
        public void ShouldFindPointInsideRingsButNotInHoles(double x, double y, bool expectedIsInside)
        {
            // when
            bool actualIsInside = ScreenHitTest.IsInsideRings(new ScreenPoint(x, y), [square, hole]);

            // then
            actualIsInside.Should().Be(expectedIsInside);
        }
    }
}
