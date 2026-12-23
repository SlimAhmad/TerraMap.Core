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
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Models.Configurations;
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxOptimizedRoutes;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit
{
    public class MapboxOptimizedRouteProviderTests
    {
        private readonly Mock<IMapboxOptimizedRouteService> mapboxOptimizedRouteServiceMock;
        private readonly MapboxOptimizedRouteProvider mapboxOptimizedRouteProvider;

        public MapboxOptimizedRouteProviderTests()
        {
            this.mapboxOptimizedRouteServiceMock = new Mock<IMapboxOptimizedRouteService>();

            this.mapboxOptimizedRouteProvider =
                new MapboxOptimizedRouteProvider(this.mapboxOptimizedRouteServiceMock.Object);
        }

        [Fact]
        public async Task ShouldGetOptimizedRouteAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            OptimizedRouteRequest inputOptimizedRouteRequest = new Filler<OptimizedRouteRequest>().Create();
            OptimizedRoute returnedValue = new Filler<OptimizedRoute>().Create();
            OptimizedRoute expectedValue = returnedValue.DeepClone();

            this.mapboxOptimizedRouteServiceMock.Setup(service =>
                service.RetrieveOptimizedRouteAsync(inputOptimizedRouteRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            OptimizedRoute actualValue =
                await this.mapboxOptimizedRouteProvider.GetOptimizedRouteAsync(
                    inputOptimizedRouteRequest,
                    cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.mapboxOptimizedRouteServiceMock.Verify(service =>
                service.RetrieveOptimizedRouteAsync(inputOptimizedRouteRequest, cancellationToken),
                    Times.Once);

            this.mapboxOptimizedRouteServiceMock.VerifyNoOtherCalls();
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

            var expectedOptimizedRouteCapabilities = new OptimizedRouteCapabilities
            {
                Profiles = [RouteProfile.Driving, RouteProfile.Cycling, RouteProfile.Walking],
                MaximumStopCount = 12,
                Attribution = "© Mapbox © OpenStreetMap"
            };

            // when
            using var mapboxOptimizedRouteProvider = new MapboxOptimizedRouteProvider(mapboxConfiguration);

            // then
            mapboxOptimizedRouteProvider.Name.Should().Be("Mapbox");
            mapboxOptimizedRouteProvider.Capabilities.Should().BeEquivalentTo(expectedOptimizedRouteCapabilities);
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
            Action createAction = () => new MapboxOptimizedRouteProvider(mapboxConfiguration);

            // then
            createAction.Should().Throw<ArgumentException>();
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}
