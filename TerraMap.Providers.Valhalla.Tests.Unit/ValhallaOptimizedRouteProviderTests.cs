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
using TerraMap.Providers.Valhalla.Models.Configurations;
using TerraMap.Providers.Valhalla.Services.Foundations.ValhallaOptimizedRoutes;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Valhalla.Tests.Unit
{
    public class ValhallaOptimizedRouteProviderTests
    {
        private readonly Mock<IValhallaOptimizedRouteService> valhallaOptimizedRouteServiceMock;
        private readonly ValhallaOptimizedRouteProvider valhallaOptimizedRouteProvider;

        public ValhallaOptimizedRouteProviderTests()
        {
            this.valhallaOptimizedRouteServiceMock = new Mock<IValhallaOptimizedRouteService>();

            this.valhallaOptimizedRouteProvider =
                new ValhallaOptimizedRouteProvider(this.valhallaOptimizedRouteServiceMock.Object);
        }

        [Fact]
        public async Task ShouldGetOptimizedRouteAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            OptimizedRouteRequest inputOptimizedRouteRequest = new Filler<OptimizedRouteRequest>().Create();
            OptimizedRoute returnedValue = new Filler<OptimizedRoute>().Create();
            OptimizedRoute expectedValue = returnedValue.DeepClone();

            this.valhallaOptimizedRouteServiceMock.Setup(service =>
                service.RetrieveOptimizedRouteAsync(inputOptimizedRouteRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            OptimizedRoute actualValue =
                await this.valhallaOptimizedRouteProvider.GetOptimizedRouteAsync(
                    inputOptimizedRouteRequest,
                    cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.valhallaOptimizedRouteServiceMock.Verify(service =>
                service.RetrieveOptimizedRouteAsync(inputOptimizedRouteRequest, cancellationToken),
                    Times.Once);

            this.valhallaOptimizedRouteServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public void ShouldDescribeWhatTheServerSupports()
        {
            // given
            var valhallaConfiguration = new ValhallaConfiguration();
            valhallaConfiguration.ServerUrl = "http://localhost:8002";

            var expectedOptimizedRouteCapabilities = new OptimizedRouteCapabilities
            {
                Profiles =
                [
                    RouteProfile.Driving,
                    RouteProfile.Cycling,
                    RouteProfile.Walking,
                    RouteProfile.Trucking
                ],

                MaximumStopCount = 19,
                Attribution = "© OpenStreetMap contributors"
            };

            // when
            using var valhallaOptimizedRouteProvider = new ValhallaOptimizedRouteProvider(valhallaConfiguration);

            // then
            valhallaOptimizedRouteProvider.Name.Should().Be("Valhalla");
            valhallaOptimizedRouteProvider.Capabilities.Should().BeEquivalentTo(expectedOptimizedRouteCapabilities);
        }

        [Fact]
        public void ShouldThrowArgumentExceptionOnCreateIfServerIsMissing()
        {
            // given
            var valhallaConfiguration = new ValhallaConfiguration();

            // when
            Action createAction = () => new ValhallaOptimizedRouteProvider(valhallaConfiguration);

            // then
            createAction.Should().Throw<ArgumentException>();
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}
