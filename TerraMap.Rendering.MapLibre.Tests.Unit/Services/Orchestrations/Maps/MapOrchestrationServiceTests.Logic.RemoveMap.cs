// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRemoveMapAsync()
        {
            // given
            // when
            await this.mapOrchestrationService.RemoveMapAsync(
                TestContext.Current.CancellationToken);

            // then
            this.sceneServiceMock.Verify(service =>
                service.RemoveStateAsync(TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
