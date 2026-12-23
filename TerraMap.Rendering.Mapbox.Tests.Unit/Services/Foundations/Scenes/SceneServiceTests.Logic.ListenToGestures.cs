// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Moq;

namespace TerraMap.Rendering.Mapbox.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldListenToGesturesAsync()
        {
            // given
            Action inputGestureHandler = () => { };

            // when
            await this.sceneService.ListenToGesturesAsync(inputGestureHandler, TestContext.Current.CancellationToken);

            // then
            this.mapboxBrokerMock.Verify(broker =>
                broker.ListenToGesturesAsync(inputGestureHandler),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
