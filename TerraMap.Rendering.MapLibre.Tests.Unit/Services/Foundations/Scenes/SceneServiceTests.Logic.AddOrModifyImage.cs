// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldAddOrModifyImageAsync()
        {
            // given
            SceneImage inputSceneImage = CreateRandomSceneImage();
            SetupMapIsCreated();

            // when
            await this.sceneService.AddOrModifyImageAsync(inputSceneImage, TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();

            this.mapLibreBrokerMock.Verify(broker =>
                broker.UpdateImageAsync(inputSceneImage),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
