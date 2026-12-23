// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Models.Configurations;
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxRoutes;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit
{
    public class MapboxRouteProviderTests
    {
        private readonly Mock<IMapboxRouteService> mapboxRouteServiceMock;
        private readonly MapboxRouteProvider mapboxRouteProvider;

        public MapboxRouteProviderTests()
        {
            this.mapboxRouteServiceMock = new Mock<IMapboxRouteService>();
            this.mapboxRouteProvider = new MapboxRouteProvider(this.mapboxRouteServiceMock.Object);
        }

        [Fact]
        public async Task ShouldGetRoutesAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            RouteRequest inputRouteRequest = new Filler<RouteRequest>().Create();
            List<Route> returnedValue = new Filler<Route>().Create(count: 3).ToList();
            List<Route> expectedValue = returnedValue.DeepClone();

            this.mapboxRouteServiceMock.Setup(service =>
                service.RetrieveRoutesAsync(inputRouteRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            List<Route> actualValue =
                await this.mapboxRouteProvider.GetRoutesAsync(inputRouteRequest, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.mapboxRouteServiceMock.Verify(service =>
                service.RetrieveRoutesAsync(inputRouteRequest, cancellationToken),
                    Times.Once);

            this.mapboxRouteServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void ShouldDescribeWhatMapboxSupports(bool isTrafficIncluded)
        {
            // given
            var mapboxConfiguration = new MapboxConfiguration
            {
                AccessToken = "pk.test",
                IsTrafficIncluded = isTrafficIncluded
            };

            var expectedRouteCapabilities = new RouteCapabilities
            {
                Profiles = [RouteProfile.Driving, RouteProfile.Cycling, RouteProfile.Walking],
                MaximumWaypointCount = 25,
                IsAlternativesSupported = true,
                Attribution = "© Mapbox © OpenStreetMap"
            };

            // when
            using var mapboxRouteProvider = new MapboxRouteProvider(mapboxConfiguration);

            // then
            mapboxRouteProvider.Name.Should().Be("Mapbox");
            mapboxRouteProvider.Capabilities.Should().BeEquivalentTo(expectedRouteCapabilities);
        }

        [Theory]
        [InlineData(null)]
        [InlineData(" ")]
        [InlineData("sk.secret")]
        public void ShouldThrowArgumentExceptionOnCreateIfAccessTokenIsInvalid(string invalidAccessToken)
        {
            // given
            var mapboxConfiguration = new MapboxConfiguration();
            mapboxConfiguration.AccessToken = invalidAccessToken;

            // when
            Action createAction = () => new MapboxRouteProvider(mapboxConfiguration);

            // then
            createAction.Should().Throw<ArgumentException>();
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}
