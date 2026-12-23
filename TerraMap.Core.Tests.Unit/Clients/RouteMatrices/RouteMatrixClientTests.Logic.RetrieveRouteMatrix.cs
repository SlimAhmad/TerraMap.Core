// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.RouteMatrices;
using Tynamix.ObjectFiller;

namespace TerraMap.Core.Tests.Unit.Clients.RouteMatrices
{
    public partial class RouteMatrixClientTests
    {
        [Fact]
        public async Task ShouldRetrieveRouteMatrixAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            RouteMatrixRequest inputRouteMatrixRequest = new Filler<RouteMatrixRequest>().Create();
            RouteMatrix returnedValue = new Filler<RouteMatrix>().Create();
            RouteMatrix expectedValue = returnedValue.DeepClone();

            this.routeMatrixServiceMock.Setup(service =>
                service.RetrieveRouteMatrixAsync(inputRouteMatrixRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            RouteMatrix actualValue =
                await this.routeMatrixClient.RetrieveRouteMatrixAsync(inputRouteMatrixRequest, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.routeMatrixServiceMock.Verify(service =>
                service.RetrieveRouteMatrixAsync(inputRouteMatrixRequest, cancellationToken),
                    Times.Once);

            this.routeMatrixServiceMock.VerifyNoOtherCalls();
        }
    }
}
