// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.Mapbox.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldListenToTapsAsync()
        {
            // given
            Func<ScreenPoint, ValueTask> inputTapHandler = _ => ValueTask.CompletedTask;

            // when
            await this.sceneService.ListenToTapsAsync(inputTapHandler, TestContext.Current.CancellationToken);

            // then
            this.mapboxBrokerMock.Verify(broker =>
                broker.ListenToTapsAsync(inputTapHandler),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
