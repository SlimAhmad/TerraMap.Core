// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Navigation.Tests.Unit.Services.Foundations.Routes
{
    public partial class RouteServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveRoutesAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            RouteRequest inputRouteRequest = CreateRandomRouteRequest();
            List<Route> randomRoutes = CreateRandomRoutes();
            List<Route> retrievedRoutes = randomRoutes;
            List<Route> expectedRoutes = retrievedRoutes.DeepClone();
            SetupCapabilities(CreateRouteCapabilities());

            this.routeBrokerMock.Setup(broker =>
                broker.GetRoutesAsync(inputRouteRequest, cancellationToken))
                    .ReturnsAsync(retrievedRoutes);

            // when
            List<Route> actualRoutes =
                await this.routeService.RetrieveRoutesAsync(inputRouteRequest, cancellationToken);

            // then
            actualRoutes.Should().BeEquivalentTo(expectedRoutes);
            VerifyCapabilitiesCall();

            this.routeBrokerMock.Verify(broker =>
                broker.GetRoutesAsync(inputRouteRequest, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
