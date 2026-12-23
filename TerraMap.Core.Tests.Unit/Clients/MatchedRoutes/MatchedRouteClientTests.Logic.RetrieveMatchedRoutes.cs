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
using TerraMap.Abstractions.MatchedRoutes;
using Tynamix.ObjectFiller;

namespace TerraMap.Core.Tests.Unit.Clients.MatchedRoutes
{
    public partial class MatchedRouteClientTests
    {
        [Fact]
        public async Task ShouldRetrieveMatchedRoutesAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            MatchedRouteRequest inputMatchedRouteRequest = new Filler<MatchedRouteRequest>().WithDates().Create();
            List<MatchedRoute> returnedValue = new Filler<MatchedRoute>().Create(count: 3).ToList();
            List<MatchedRoute> expectedValue = returnedValue.DeepClone();

            this.matchedRouteServiceMock.Setup(service =>
                service.RetrieveMatchedRoutesAsync(inputMatchedRouteRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            List<MatchedRoute> actualValue =
                await this.matchedRouteClient.RetrieveMatchedRoutesAsync(inputMatchedRouteRequest, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.matchedRouteServiceMock.Verify(service =>
                service.RetrieveMatchedRoutesAsync(inputMatchedRouteRequest, cancellationToken),
                    Times.Once);

            this.matchedRouteServiceMock.VerifyNoOtherCalls();
        }
    }
}
