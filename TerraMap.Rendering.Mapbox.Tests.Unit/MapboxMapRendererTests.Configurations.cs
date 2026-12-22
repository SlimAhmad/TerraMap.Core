// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Reflection;
using FluentAssertions;
using Moq;
using TerraMap.Rendering.Mapbox.Brokers.Mapboxes;
using TerraMap.Rendering.Mapbox.Models.Renderers;

namespace TerraMap.Rendering.Mapbox.Tests.Unit
{
    public partial class MapboxMapRendererTests
    {
        [Fact]
        public void ShouldThrowArgumentNullExceptionIfConfigurationIsNull()
        {
            // given
            MapboxMapRendererConfiguration noConfiguration = null;

            // when
            Action createAction = () => CreateRenderer(noConfiguration);

            // then
            createAction.Should().Throw<ArgumentNullException>();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void ShouldThrowArgumentExceptionIfAccessTokenIsMissing(string missingAccessToken)
        {
            // given
            var configuration = new MapboxMapRendererConfiguration();
            configuration.AccessToken = missingAccessToken;

            // when
            Action createAction = () => CreateRenderer(configuration);

            // then
            createAction.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void ShouldThrowArgumentExceptionWithoutTokenIfAccessTokenIsSecret()
        {
            // given
            var configuration = new MapboxMapRendererConfiguration();
            configuration.AccessToken = "sk." + Guid.NewGuid();

            // when
            Action createAction = () => CreateRenderer(configuration);

            // then
            createAction.Should().Throw<ArgumentException>()
                .Which.Message.Should().NotContain(configuration.AccessToken);
        }

        [Fact]
        public void ShouldCreateRendererIfConfigurationIsValid()
        {
            // given
            var configuration = new MapboxMapRendererConfiguration();
            configuration.AccessToken = "pk." + Guid.NewGuid();

            // when
            MapboxMapRenderer mapboxMapRenderer = CreateRenderer(configuration);

            // then
            mapboxMapRenderer.Name.Should().Be("Mapbox");
        }

        private static MapboxMapRenderer CreateRenderer(MapboxMapRendererConfiguration configuration)
        {
            try
            {
                return new Mock<MapboxMapRenderer>(configuration, new Mock<IMapboxBroker>().Object)
                {
                    CallBase = true
                }.Object;
            }
            catch (TargetInvocationException targetInvocationException)
            {
                throw targetInvocationException.InnerException;
            }
        }
    }
}
