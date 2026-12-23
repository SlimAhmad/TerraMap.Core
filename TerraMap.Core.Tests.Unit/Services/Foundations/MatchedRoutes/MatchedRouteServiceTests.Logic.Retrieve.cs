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
using TerraMap.Abstractions.MatchedRoutes;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.MatchedRoutes
{
    public partial class MatchedRouteServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveMatchedRoutesAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            MatchedRouteRequest inputMatchedRouteRequest = CreateRandomMatchedRouteRequest();
            List<MatchedRoute> randomMatchedRoutes = CreateRandomMatchedRoutes();
            List<MatchedRoute> retrievedMatchedRoutes = randomMatchedRoutes;
            List<MatchedRoute> expectedMatchedRoutes = retrievedMatchedRoutes.DeepClone();
            SetupCapabilities(CreateMatchedRouteCapabilities());

            this.matchedRouteBrokerMock.Setup(broker =>
                broker.GetMatchedRoutesAsync(inputMatchedRouteRequest, cancellationToken))
                    .ReturnsAsync(retrievedMatchedRoutes);

            // when
            List<MatchedRoute> actualMatchedRoutes =
                await this.matchedRouteService.RetrieveMatchedRoutesAsync(inputMatchedRouteRequest, cancellationToken);

            // then
            actualMatchedRoutes.Should().BeEquivalentTo(expectedMatchedRoutes);
            VerifyCapabilitiesCall();

            this.matchedRouteBrokerMock.Verify(broker =>
                broker.GetMatchedRoutesAsync(inputMatchedRouteRequest, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
