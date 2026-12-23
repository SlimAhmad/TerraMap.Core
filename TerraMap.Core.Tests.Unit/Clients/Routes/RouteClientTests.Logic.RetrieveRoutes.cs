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
using Tynamix.ObjectFiller;

namespace TerraMap.Core.Tests.Unit.Clients.Routes
{
    public partial class RouteClientTests
    {
        [Fact]
        public async Task ShouldRetrieveRoutesAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            RouteRequest inputRouteRequest = new Filler<RouteRequest>().Create();
            List<Route> returnedValue = new Filler<Route>().Create(count: 3).ToList();
            List<Route> expectedValue = returnedValue.DeepClone();

            this.routeProcessingServiceMock.Setup(service =>
                service.RetrieveRoutesAsync(inputRouteRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            List<Route> actualValue =
                await this.routeClient.RetrieveRoutesAsync(inputRouteRequest, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.routeProcessingServiceMock.Verify(service =>
                service.RetrieveRoutesAsync(inputRouteRequest, cancellationToken),
                    Times.Once);

            this.routeProcessingServiceMock.VerifyNoOtherCalls();
        }
    }
}
