// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldAddOrModifyImageAsync()
        {
            // given
            var inputMapImage = new MapImage();
            var sceneImage = new SceneImage();

            this.surfaceServiceMock.Setup(service =>
                service.RetrieveSceneImageAsync(inputMapImage, TestContext.Current.CancellationToken))
                    .ReturnsAsync(sceneImage);

            // when
            await this.mapOrchestrationService.AddOrModifyImageAsync(
                inputMapImage,
                TestContext.Current.CancellationToken);

            // then
            this.surfaceServiceMock.Verify(service =>
                service.RetrieveSceneImageAsync(inputMapImage, TestContext.Current.CancellationToken),
                    Times.Once);

            this.sceneServiceMock.Verify(service =>
                service.AddOrModifyImageAsync(sceneImage, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
