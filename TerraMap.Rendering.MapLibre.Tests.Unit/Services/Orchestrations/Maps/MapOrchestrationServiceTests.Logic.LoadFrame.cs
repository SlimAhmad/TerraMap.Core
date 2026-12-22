// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldLoadFrameAsync()
        {
            // given
            var frame = new SceneImage();

            this.sceneServiceMock.Setup(service =>
                service.RetrieveFrameAsync(TestContext.Current.CancellationToken))
                    .ReturnsAsync(frame);

            // when
            await this.mapOrchestrationService.LoadFrameAsync(TestContext.Current.CancellationToken);

            // then
            this.sceneServiceMock.Verify(service =>
                service.RetrieveFrameAsync(TestContext.Current.CancellationToken),
                    Times.Once);

            this.surfaceServiceMock.Verify(service =>
                service.ModifyFrameAsync(frame, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
