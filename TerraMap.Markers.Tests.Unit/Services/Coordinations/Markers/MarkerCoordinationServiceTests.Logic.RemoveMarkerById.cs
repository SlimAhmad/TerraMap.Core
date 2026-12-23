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
        public async Task ShouldRemoveMarkerByIdAndItsRouteAsync()
        {
            // given
            string inputId = GetRandomString();

            // when
            await this.markerCoordinationService.RemoveMarkerByIdAsync(
                inputId,
                TestContext.Current.CancellationToken);

            // then
            this.markerOrchestrationServiceMock.Verify(service =>
                service.RemoveMarkerByIdAsync(inputId, TestContext.Current.CancellationToken),
                    Times.Once);

            this.routeOrchestrationServiceMock.Verify(service =>
                service.RemoveRouteByMarkerIdAsync(inputId, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
