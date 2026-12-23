// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Moq;
using TerraMap.Blazor.Models.Renderers;

namespace TerraMap.Blazor.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldListenToOverlayMovesAsync()
        {
            // given
            Action<WebMapOverlayMovedEventArgs> inputOverlayMoveHandler = _ => { };

            // when
            await this.mapOrchestrationService.ListenToOverlayMovesAsync(
                inputOverlayMoveHandler,
                TestContext.Current.CancellationToken);

            // then
            this.sceneServiceMock.Verify(service =>
                service.ListenToOverlayMovesAsync(
                    inputOverlayMoveHandler,
                    TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
