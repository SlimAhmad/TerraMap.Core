// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using FluentAssertions;
using TerraMap.Rendering.MapLibre.Styles;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Styles
{
    public partial class ZoomScaleTests
    {
        [Fact]
        public void ShouldGetNativeZoomOneLevelLower()
        {
            // given
            double inputZoom = 5.5;

            // when
            double actualNativeZoom = ZoomScale.ToNative(inputZoom);

            // then
            actualNativeZoom.Should().Be(4.5);
        }

        [Fact]
        public void ShouldGetZoomOneLevelHigherThanNativeZoom()
        {
            // given
            double inputNativeZoom = 4.5;

            // when
            double actualZoom = ZoomScale.FromNative(inputNativeZoom);

            // then
            actualZoom.Should().Be(5.5);
        }
    }
}
