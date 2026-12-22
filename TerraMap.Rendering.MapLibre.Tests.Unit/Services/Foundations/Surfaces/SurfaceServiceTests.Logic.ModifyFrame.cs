// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Surfaces
{
    public partial class SurfaceServiceTests
    {
        [Fact]
        public async Task ShouldModifyFrameAsync()
        {
            // given
            var inputSceneImage = new SceneImage();

            // when
            await this.surfaceService.ModifyFrameAsync(inputSceneImage, TestContext.Current.CancellationToken);

            // then
            this.surfaceBrokerMock.Verify(broker =>
                broker.UpdateFrameAsync(inputSceneImage),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
