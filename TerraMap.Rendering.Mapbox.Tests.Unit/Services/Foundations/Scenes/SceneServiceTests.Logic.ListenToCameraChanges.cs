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
        public async Task ShouldListenToCameraChangesAsync()
        {
            // given
            Action<MapCamera> inputCameraChangeHandler = _ => { };

            // when
            await this.sceneService.ListenToCameraChangesAsync(
                inputCameraChangeHandler,
                TestContext.Current.CancellationToken);

            // then
            this.mapboxBrokerMock.Verify(broker =>
                broker.ListenToCameraChangesAsync(inputCameraChangeHandler),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
