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

namespace TerraMap.Navigation.Tests.Unit.Services.Processings.Routes
{
    public partial class RouteProcessingServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveFastestRouteAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            RouteRequest inputRouteRequest = CreateRandomRouteRequest();
            List<Route> retrievedRoutes = CreateRandomRoutes();
            Route expectedRoute = retrievedRoutes.OrderBy(route => route.Duration).First();

            this.routeServiceMock.Setup(service =>
                service.RetrieveRoutesAsync(inputRouteRequest, cancellationToken))
                    .ReturnsAsync(retrievedRoutes);

            // when
            Route actualRoute =
                await this.routeProcessingService.RetrieveFastestRouteAsync(
                    inputRouteRequest,
                    cancellationToken);

            // then
            actualRoute.Should().BeSameAs(expectedRoute);

            this.routeServiceMock.Verify(service =>
                service.RetrieveRoutesAsync(inputRouteRequest, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
