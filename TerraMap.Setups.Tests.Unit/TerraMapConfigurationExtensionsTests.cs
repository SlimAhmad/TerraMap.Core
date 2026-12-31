// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Configurations;
using TerraMap.Navigation;
using TerraMap.Providers.Nominatim;
using TerraMap.Providers.OpenStreetMap;
using TerraMap.Providers.OpenStreetMap.Models.Configurations;
using TerraMap.Providers.Osrm;
using TerraMap.Providers.Valhalla;
using TerraMap.Providers.Vroom;

namespace TerraMap.Setups.Tests.Unit
{
    public class TerraMapConfigurationExtensionsTests
    {
        [Fact]
        public void ShouldUseOpenStreetMap()
        {
            // given
            var terraMapConfiguration = new TerraMapConfiguration();

            // when
            TerraMapConfiguration actualConfiguration =
                terraMapConfiguration.UseOpenStreetMap(userAgent: "FleetApp/1.0");

            // then
            actualConfiguration.Should().BeSameAs(terraMapConfiguration);
            actualConfiguration.TileProvider.Should().BeOfType<OpenStreetMapTileProvider>();
        }

        [Fact]
        public void ShouldUseOsrm()
        {
            // given
            var terraMapConfiguration = new TerraMapConfiguration();

            // when
            TerraMapConfiguration actualConfiguration =
                terraMapConfiguration.UseOsrm(serverUrl: "http://localhost:5000");

            // then
            actualConfiguration.Should().BeSameAs(terraMapConfiguration);
            actualConfiguration.RouteProvider.Should().BeOfType<OsrmRouteProvider>();
            actualConfiguration.OptimizedRouteProvider.Should().BeOfType<OsrmOptimizedRouteProvider>();
            actualConfiguration.RouteMatrixProvider.Should().BeOfType<OsrmRouteMatrixProvider>();
            actualConfiguration.MatchedRouteProvider.Should().BeOfType<OsrmMatchedRouteProvider>();
        }

        [Fact]
        public void ShouldUseValhalla()
        {
            // given
            var terraMapConfiguration = new TerraMapConfiguration();

            // when
            TerraMapConfiguration actualConfiguration =
                terraMapConfiguration.UseValhalla(serverUrl: "http://localhost:8002");

            // then
            actualConfiguration.Should().BeSameAs(terraMapConfiguration);
            actualConfiguration.RouteProvider.Should().BeOfType<ValhallaRouteProvider>();
            actualConfiguration.OptimizedRouteProvider.Should().BeOfType<ValhallaOptimizedRouteProvider>();
            actualConfiguration.RouteMatrixProvider.Should().BeOfType<ValhallaRouteMatrixProvider>();
        }

        [Fact]
        public void ShouldUseVroom()
        {
            // given
            var terraMapConfiguration = new TerraMapConfiguration();

            // when
            TerraMapConfiguration actualConfiguration =
                terraMapConfiguration.UseVroom(serverUrl: "http://localhost:3000");

            // then
            actualConfiguration.Should().BeSameAs(terraMapConfiguration);
            actualConfiguration.FleetPlanProvider.Should().BeOfType<VroomFleetPlanProvider>();
        }

        [Fact]
        public void ShouldUseNominatim()
        {
            // given
            var terraMapConfiguration = new TerraMapConfiguration();

            // when
            TerraMapConfiguration actualConfiguration =
                terraMapConfiguration.UseNominatim(serverUrl: "http://localhost:8080", userAgent: "FleetApp/1.0");

            // then
            actualConfiguration.Should().BeSameAs(terraMapConfiguration);
            actualConfiguration.AddressProvider.Should().BeOfType<NominatimAddressProvider>();
            actualConfiguration.PlaceProvider.Should().BeOfType<NominatimPlaceProvider>();
        }

        [Fact]
        public void ShouldUseNavigationWithRouteProviderThatIsSet()
        {
            // given
            ILocationProvider locationProvider = new Mock<ILocationProvider>().Object;
            var routeProviderMock = new Mock<IRouteProvider>();
            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.RouteProvider = routeProviderMock.Object;

            routeProviderMock.Setup(provider => provider.Capabilities)
                .Returns(new RouteCapabilities());

            // when
            TerraMapConfiguration actualConfiguration =
                terraMapConfiguration.UseNavigation(locationProvider);

            // then
            actualConfiguration.Should().BeSameAs(terraMapConfiguration);
            actualConfiguration.LocationProvider.Should().BeSameAs(locationProvider);
            actualConfiguration.NavigationProvider.Should().BeOfType<ManagedNavigationProvider>();
        }

        [Fact]
        public void ShouldThrowOnUseNavigationIfNoRouteProviderIsSet()
        {
            // given
            var terraMapConfiguration = new TerraMapConfiguration();

            // when
            Action useNavigationAction = () =>
                terraMapConfiguration.UseNavigation(new Mock<ILocationProvider>().Object);

            // then
            useNavigationAction.Should().Throw<InvalidOperationException>().WithMessage("*UseOsrm*");
        }

        [Fact]
        public void ShouldPassLoggerFactoryOnlyIfProviderHasNone()
        {
            // given
            ILoggerFactory loggerFactory = NullLoggerFactory.Instance;
            ILoggerFactory otherLoggerFactory = new Mock<ILoggerFactory>().Object;
            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.LoggerFactory = loggerFactory;
            var openStreetMapConfiguration = new OpenStreetMapConfiguration();
            openStreetMapConfiguration.UserAgent = "FleetApp/1.0";

            var otherOpenStreetMapConfiguration = new OpenStreetMapConfiguration
            {
                UserAgent = "FleetApp/1.0",
                LoggerFactory = otherLoggerFactory
            };

            // when
            terraMapConfiguration.UseOpenStreetMap(openStreetMapConfiguration);
            terraMapConfiguration.UseOpenStreetMap(otherOpenStreetMapConfiguration);

            // then
            openStreetMapConfiguration.LoggerFactory.Should().BeSameAs(loggerFactory);
            otherOpenStreetMapConfiguration.LoggerFactory.Should().BeSameAs(otherLoggerFactory);
        }

        [Fact]
        public void ShouldThrowIfConfigurationIsNull()
        {
            // given
            TerraMapConfiguration noTerraMapConfiguration = null;

            // when
            Action useOpenStreetMapAction = () =>
                noTerraMapConfiguration.UseOpenStreetMap(userAgent: "FleetApp/1.0");

            // then
            useOpenStreetMapAction.Should().Throw<ArgumentNullException>();
        }
    }
}
