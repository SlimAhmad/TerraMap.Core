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
    public class MapboxWebMapRendererTests
    {
        private readonly IJSRuntime jsRuntime = new Mock<IJSRuntime>().Object;

        [Fact]
        public void ShouldThrowArgumentNullExceptionIfConfigurationIsNull()
        {
            // given
            MapboxWebMapRendererConfiguration noConfiguration = null;

            // when
            Action createAction = () => new MapboxWebMapRenderer(noConfiguration, this.jsRuntime);

            // then
            createAction.Should().Throw<ArgumentNullException>();
        }
    }
}
