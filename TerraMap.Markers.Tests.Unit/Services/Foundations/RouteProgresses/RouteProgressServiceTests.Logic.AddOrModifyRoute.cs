// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Markers.Models.Routes;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.RouteProgresses
{
    public partial class RouteProgressServiceTests
    {
        [Fact]
        public async Task ShouldAddOrModifyRouteAsync()
        {
            // given
            MarkerRoute inputMarkerRoute = CreateMarkerRoute();
            var expectedRouteProgress = new RouteProgress();
            expectedRouteProgress.Route = CreateMarkerRoute();

            // when
            RouteProgress actualRouteProgress = await this.routeProgressService.AddOrModifyRouteAsync(
                inputMarkerRoute,
                TestContext.Current.CancellationToken);

            // The app can change its own route afterwards.
            inputMarkerRoute.Coordinates.Clear();

            // then
            actualRouteProgress.Should().BeEquivalentTo(expectedRouteProgress);

            this.routeProgressBrokerMock.Verify(broker =>
                broker.InsertOrUpdateRouteProgressAsync(actualRouteProgress),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
