// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Models.Configurations;
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxRouteMatrices;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit
{
    public class MapboxRouteMatrixProviderTests
    {
        private readonly Mock<IMapboxRouteMatrixService> mapboxRouteMatrixServiceMock;
        private readonly MapboxRouteMatrixProvider mapboxRouteMatrixProvider;

        public MapboxRouteMatrixProviderTests()
        {
            this.mapboxRouteMatrixServiceMock = new Mock<IMapboxRouteMatrixService>();
            this.mapboxRouteMatrixProvider = new MapboxRouteMatrixProvider(this.mapboxRouteMatrixServiceMock.Object);
        }

        [Fact]
        public async Task ShouldGetRouteMatrixAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            RouteMatrixRequest inputRouteMatrixRequest = new Filler<RouteMatrixRequest>().Create();
            RouteMatrix returnedValue = new Filler<RouteMatrix>().Create();
            RouteMatrix expectedValue = returnedValue.DeepClone();

            this.mapboxRouteMatrixServiceMock.Setup(service =>
                service.RetrieveRouteMatrixAsync(inputRouteMatrixRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            RouteMatrix actualValue =
                await this.mapboxRouteMatrixProvider.GetRouteMatrixAsync(inputRouteMatrixRequest, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.mapboxRouteMatrixServiceMock.Verify(service =>
                service.RetrieveRouteMatrixAsync(inputRouteMatrixRequest, cancellationToken),
                    Times.Once);

            this.mapboxRouteMatrixServiceMock.VerifyNoOtherCalls();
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

            var expectedRouteMatrixCapabilities = new RouteMatrixCapabilities
            {
                Profiles = [RouteProfile.Driving, RouteProfile.Cycling, RouteProfile.Walking],
                MaximumCoordinateCount = isTrafficIncluded ? 10 : 25,
                Attribution = "© Mapbox © OpenStreetMap"
            };

            // when
            using var mapboxRouteMatrixProvider = new MapboxRouteMatrixProvider(mapboxConfiguration);

            // then
            mapboxRouteMatrixProvider.Name.Should().Be("Mapbox");
            mapboxRouteMatrixProvider.Capabilities.Should().BeEquivalentTo(expectedRouteMatrixCapabilities);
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
            Action createAction = () => new MapboxRouteMatrixProvider(mapboxConfiguration);

            // then
            createAction.Should().Throw<ArgumentException>();
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}
