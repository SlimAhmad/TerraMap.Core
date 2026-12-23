// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System.Threading.Tasks;
using Moq;

namespace TerraMap.Markers.Tests.Unit.Services.Coordinations.Markers
{
    public partial class MarkerCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldRemoveRouteByMarkerIdAsync()
        {
            // given
            string inputId = GetRandomString();

            // when
            await this.markerCoordinationService.RemoveRouteByMarkerIdAsync(
                inputId,
                TestContext.Current.CancellationToken);

            // then
            this.routeOrchestrationServiceMock.Verify(service =>
                service.RemoveRouteByMarkerIdAsync(inputId, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
