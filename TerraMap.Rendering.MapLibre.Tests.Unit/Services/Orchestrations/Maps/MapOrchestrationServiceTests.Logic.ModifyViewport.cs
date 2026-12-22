// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldModifyViewportAsync()
        {
            // given
            var inputMapViewport = new MapViewport();

            // when
            await this.mapOrchestrationService.ModifyViewportAsync(
                inputMapViewport,
                TestContext.Current.CancellationToken);

            // then
            this.sceneServiceMock.Verify(service =>
                service.ModifyViewportAsync(inputMapViewport, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
