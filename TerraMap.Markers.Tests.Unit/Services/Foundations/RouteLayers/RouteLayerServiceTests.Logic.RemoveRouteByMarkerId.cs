// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System.Threading.Tasks;
using Moq;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.RouteLayers
{
    public partial class RouteLayerServiceTests
    {
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ShouldRemoveRouteByMarkerIdIfItIsOnMapAsync(bool isRouteCreated)
        {
            // given
            SetupIsRouteCreated(isRouteCreated);

            // when
            await this.routeLayerService.RemoveRouteByMarkerIdAsync(
                MarkerId,
                TestContext.Current.CancellationToken);

            // then
            VerifyIsRouteCreatedRead();

            this.mapBrokerMock.Verify(broker =>
                broker.DeleteRouteByMarkerIdAsync(MarkerId, TestContext.Current.CancellationToken),
                    isRouteCreated ? Times.Once : Times.Never);

            VerifyNoOtherCalls();
        }
    }
}
