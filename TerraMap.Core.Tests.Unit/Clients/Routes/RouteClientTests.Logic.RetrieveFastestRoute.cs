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
        public async Task ShouldRetrieveFastestRouteAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            RouteRequest inputRouteRequest = new Filler<RouteRequest>().Create();
            Route returnedValue = new Filler<Route>().Create();
            Route expectedValue = returnedValue.DeepClone();

            this.routeProcessingServiceMock.Setup(service =>
                service.RetrieveFastestRouteAsync(inputRouteRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            Route actualValue =
                await this.routeClient.RetrieveFastestRouteAsync(inputRouteRequest, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.routeProcessingServiceMock.Verify(service =>
                service.RetrieveFastestRouteAsync(inputRouteRequest, cancellationToken),
                    Times.Once);

            this.routeProcessingServiceMock.VerifyNoOtherCalls();
        }
    }
}
