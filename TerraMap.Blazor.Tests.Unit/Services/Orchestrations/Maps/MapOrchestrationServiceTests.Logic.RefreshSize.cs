// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;

namespace TerraMap.Blazor.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRefreshSizeAsync()
        {
            // given


            // when
            await this.mapOrchestrationService.RefreshSizeAsync(
                TestContext.Current.CancellationToken);

            // then
            this.sceneServiceMock.Verify(service =>
                service.RefreshSizeAsync(TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
