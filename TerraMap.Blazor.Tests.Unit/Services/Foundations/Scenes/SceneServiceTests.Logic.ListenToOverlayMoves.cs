// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Moq;
using TerraMap.Blazor.Models.Renderers;

namespace TerraMap.Blazor.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldListenToOverlayMovesAsync()
        {
            // given
            Action<WebMapOverlayMovedEventArgs> inputOverlayMoveHandler = _ => { };

            // when
            await this.sceneService.ListenToOverlayMovesAsync(
                inputOverlayMoveHandler,
                TestContext.Current.CancellationToken);

            // then
            this.webMapBrokerMock.Verify(broker =>
                broker.ListenToOverlayMovesAsync(inputOverlayMoveHandler),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
