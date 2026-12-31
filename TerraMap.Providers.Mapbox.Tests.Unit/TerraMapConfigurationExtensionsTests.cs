// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using FluentAssertions;
using TerraMap.Core.Models.Configurations;

namespace TerraMap.Providers.Mapbox.Tests.Unit
{
    public class TerraMapConfigurationExtensionsTests
    {
        [Fact]
        public void ShouldUseMapbox()
        {
            // given
            var terraMapConfiguration = new TerraMapConfiguration();

            // when
            TerraMapConfiguration actualConfiguration =
                terraMapConfiguration.UseMapbox(accessToken: "pk.test");

            // then
            actualConfiguration.Should().BeSameAs(terraMapConfiguration);
            actualConfiguration.TileProvider.Should().BeOfType<MapboxTileProvider>();
            actualConfiguration.RouteProvider.Should().BeOfType<MapboxRouteProvider>();
            actualConfiguration.AddressProvider.Should().BeOfType<MapboxAddressProvider>();
            actualConfiguration.PlaceProvider.Should().BeOfType<MapboxPlaceProvider>();
            actualConfiguration.OptimizedRouteProvider.Should().BeOfType<MapboxOptimizedRouteProvider>();
            actualConfiguration.RouteMatrixProvider.Should().BeOfType<MapboxRouteMatrixProvider>();
            actualConfiguration.MatchedRouteProvider.Should().BeOfType<MapboxMatchedRouteProvider>();
        }
    }
}
