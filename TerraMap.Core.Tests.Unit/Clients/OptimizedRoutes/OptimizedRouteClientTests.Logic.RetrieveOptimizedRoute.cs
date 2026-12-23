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
using TerraMap.Abstractions.OptimizedRoutes;
using Tynamix.ObjectFiller;

namespace TerraMap.Core.Tests.Unit.Clients.OptimizedRoutes
{
    public partial class OptimizedRouteClientTests
    {
        [Fact]
        public async Task ShouldRetrieveOptimizedRouteAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            OptimizedRouteRequest inputOptimizedRouteRequest = new Filler<OptimizedRouteRequest>().Create();
            OptimizedRoute returnedValue = new Filler<OptimizedRoute>().Create();
            OptimizedRoute expectedValue = returnedValue.DeepClone();

            this.optimizedRouteServiceMock.Setup(service =>
                service.RetrieveOptimizedRouteAsync(inputOptimizedRouteRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            OptimizedRoute actualValue =
                await this.optimizedRouteClient.RetrieveOptimizedRouteAsync(
                    inputOptimizedRouteRequest,
                    cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.optimizedRouteServiceMock.Verify(service =>
                service.RetrieveOptimizedRouteAsync(inputOptimizedRouteRequest, cancellationToken),
                    Times.Once);

            this.optimizedRouteServiceMock.VerifyNoOtherCalls();
        }
    }
}
