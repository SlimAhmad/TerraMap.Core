// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Core.Tests.Unit.Services.Processings.Routes
{
    public partial class RouteProcessingServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveRoutesAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            RouteRequest inputRouteRequest = CreateRandomRouteRequest();
            List<Route> retrievedRoutes = CreateRandomRoutes();
            List<Route> expectedRoutes = retrievedRoutes.DeepClone();

            this.routeServiceMock.Setup(service =>
                service.RetrieveRoutesAsync(inputRouteRequest, cancellationToken))
                    .ReturnsAsync(retrievedRoutes);

            // when
            List<Route> actualRoutes =
                await this.routeProcessingService.RetrieveRoutesAsync(inputRouteRequest, cancellationToken);

            // then
            actualRoutes.Should().BeEquivalentTo(expectedRoutes);

            this.routeServiceMock.Verify(service =>
                service.RetrieveRoutesAsync(inputRouteRequest, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
