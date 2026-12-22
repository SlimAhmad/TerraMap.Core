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

        [Theory]
        [InlineData(null, "https://example.com")]
        [InlineData(" ", "https://example.com")]
        [InlineData("pk.test", null)]
        [InlineData("pk.test", " ")]
        public void ShouldThrowArgumentExceptionIfSettingIsMissing(string accessToken, string libraryUrl)
        {
            // given
            var configuration = new MapboxWebMapRendererConfiguration
            {
                AccessToken = accessToken,
                LibraryUrl = libraryUrl
            };

            // when
            Action createAction = () => new MapboxWebMapRenderer(configuration, this.jsRuntime);

            // then
            createAction.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void ShouldThrowArgumentExceptionWithoutTokenIfAccessTokenIsSecret()
        {
            // given
            var configuration = new MapboxWebMapRendererConfiguration();
            configuration.AccessToken = "sk." + Guid.NewGuid();

            // when
            Action createAction = () => new MapboxWebMapRenderer(configuration, this.jsRuntime);

            // then
            createAction.Should().Throw<ArgumentException>()
                .Which.Message.Should().NotContain(configuration.AccessToken);
        }
    }
}
