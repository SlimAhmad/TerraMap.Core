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
        public async Task ShouldStopFollowingAsync()
        {
            // when
            await this.mapOrchestrationService.StopFollowingAsync(TestContext.Current.CancellationToken);

            // then
            this.sceneServiceMock.Verify(service =>
                service.StopFollowingAsync(TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
