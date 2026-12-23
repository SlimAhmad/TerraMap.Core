// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Blazor.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldListenToTileFailuresAsync()
        {
            // given
            Action<MapTileFailure> inputTileFailureHandler = _ => { };

            // when
            await this.sceneService.ListenToTileFailuresAsync(
                inputTileFailureHandler,
                TestContext.Current.CancellationToken);

            // then
            this.webMapBrokerMock.Verify(broker =>
                broker.ListenToTileFailuresAsync(inputTileFailureHandler),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
