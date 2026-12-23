// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System.Threading.Tasks;
using Moq;

namespace TerraMap.Markers.Tests.Unit.Services.Orchestrations.Routes
{
    public partial class RouteOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRemoveRouteByMarkerIdAsync()
        {
            // given
            string inputId = GetRandomString();

            // when
            await this.routeOrchestrationService.RemoveRouteByMarkerIdAsync(
                inputId,
                TestContext.Current.CancellationToken);

            // then
            this.routeProgressServiceMock.Verify(service =>
                service.RemoveRouteByMarkerIdAsync(inputId, TestContext.Current.CancellationToken),
                    Times.Once);

            this.routeLayerServiceMock.Verify(service =>
                service.RemoveRouteByMarkerIdAsync(inputId, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
