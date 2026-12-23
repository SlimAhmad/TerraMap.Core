// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System.Threading.Tasks;
using Moq;
using TerraMap.Markers.Models.Routes;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.RouteLayers
{
    public partial class RouteLayerServiceTests
    {
        [Fact]
        public async Task ShouldAddOrModifyRouteAsync()
        {
            // given
            MarkerRoute inputMarkerRoute = CreateMarkerRoute();

            // when
            await this.routeLayerService.AddOrModifyRouteAsync(
                inputMarkerRoute,
                TestContext.Current.CancellationToken);

            // then
            this.mapBrokerMock.Verify(broker =>
                broker.InsertOrUpdateRouteAsync(inputMarkerRoute, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
