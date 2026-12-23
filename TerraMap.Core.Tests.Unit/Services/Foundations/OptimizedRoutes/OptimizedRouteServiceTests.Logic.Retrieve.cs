// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.OptimizedRoutes;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.OptimizedRoutes
{
    public partial class OptimizedRouteServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveOptimizedRouteAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            OptimizedRouteRequest inputOptimizedRouteRequest = CreateRandomOptimizedRouteRequest();
            OptimizedRoute randomOptimizedRoute = CreateRandomOptimizedRoute();
            OptimizedRoute retrievedOptimizedRoute = randomOptimizedRoute;
            OptimizedRoute expectedOptimizedRoute = retrievedOptimizedRoute.DeepClone();
            SetupCapabilities(CreateOptimizedRouteCapabilities());

            this.optimizedRouteBrokerMock.Setup(broker =>
                broker.GetOptimizedRouteAsync(inputOptimizedRouteRequest, cancellationToken))
                    .ReturnsAsync(retrievedOptimizedRoute);

            // when
            OptimizedRoute actualOptimizedRoute =
                await this.optimizedRouteService.RetrieveOptimizedRouteAsync(
                    inputOptimizedRouteRequest,
                    cancellationToken);

            // then
            actualOptimizedRoute.Should().BeEquivalentTo(expectedOptimizedRoute);
            VerifyCapabilitiesCall();

            this.optimizedRouteBrokerMock.Verify(broker =>
                broker.GetOptimizedRouteAsync(inputOptimizedRouteRequest, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
