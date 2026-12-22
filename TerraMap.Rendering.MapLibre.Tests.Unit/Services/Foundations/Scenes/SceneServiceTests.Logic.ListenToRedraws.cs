// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Moq;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldListenToRedrawsAsync()
        {
            // given
            Action inputRedrawHandler = () => { };

            // when
            await this.sceneService.ListenToRedrawsAsync(inputRedrawHandler, TestContext.Current.CancellationToken);

            // then
            this.mapLibreBrokerMock.Verify(broker =>
                broker.ListenToRedrawsAsync(inputRedrawHandler),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
