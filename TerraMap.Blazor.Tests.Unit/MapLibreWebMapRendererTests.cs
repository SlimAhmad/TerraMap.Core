// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using FluentAssertions;
using Microsoft.JSInterop;
using Moq;
using TerraMap.Blazor.Models.Renderers;

namespace TerraMap.Blazor.Tests.Unit
{
    public class MapLibreWebMapRendererTests
    {
        [Fact]
        public void ShouldThrowArgumentNullExceptionIfConfigurationIsNull()
        {
            // given
            MapLibreWebMapRendererConfiguration noConfiguration = null;
            IJSRuntime jsRuntime = new Mock<IJSRuntime>().Object;

            // when
            Action createAction = () => new MapLibreWebMapRenderer(noConfiguration, jsRuntime);

            // then
            createAction.Should().Throw<ArgumentNullException>();
        }

        [Fact]
        public void ShouldThrowArgumentNullExceptionIfJavaScriptRuntimeIsNull()
        {
            // given
            var configuration = new MapLibreWebMapRendererConfiguration();
            IJSRuntime noJSRuntime = null;

            // when
            Action createAction = () => new MapLibreWebMapRenderer(configuration, noJSRuntime);

            // then
            createAction.Should().Throw<ArgumentNullException>();
        }
    }
}
