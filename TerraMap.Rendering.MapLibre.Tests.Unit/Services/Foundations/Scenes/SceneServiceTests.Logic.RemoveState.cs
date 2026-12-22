// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldRemoveStateAsync()
        {
            // given . when
            await this.sceneService.RemoveStateAsync(TestContext.Current.CancellationToken);

            // then
            this.mapLibreBrokerMock.Verify(broker =>
                broker.DeleteMapAsync(),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
