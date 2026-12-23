// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.RouteMatrices;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.RouteMatrices
{
    public partial class RouteMatrixServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveRouteMatrixAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            RouteMatrixRequest inputRouteMatrixRequest = CreateRandomRouteMatrixRequest();
            RouteMatrix randomRouteMatrix = CreateRandomRouteMatrix();
            RouteMatrix retrievedRouteMatrix = randomRouteMatrix;
            RouteMatrix expectedRouteMatrix = retrievedRouteMatrix.DeepClone();
            SetupCapabilities(CreateRouteMatrixCapabilities());

            this.routeMatrixBrokerMock.Setup(broker =>
                broker.GetRouteMatrixAsync(inputRouteMatrixRequest, cancellationToken))
                    .ReturnsAsync(retrievedRouteMatrix);

            // when
            RouteMatrix actualRouteMatrix =
                await this.routeMatrixService.RetrieveRouteMatrixAsync(inputRouteMatrixRequest, cancellationToken);

            // then
            actualRouteMatrix.Should().BeEquivalentTo(expectedRouteMatrix);
            VerifyCapabilitiesCall();

            this.routeMatrixBrokerMock.Verify(broker =>
                broker.GetRouteMatrixAsync(inputRouteMatrixRequest, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
