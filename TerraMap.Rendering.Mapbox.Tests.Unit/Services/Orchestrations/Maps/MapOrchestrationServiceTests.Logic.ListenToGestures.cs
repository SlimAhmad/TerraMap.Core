// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Moq;

namespace TerraMap.Rendering.Mapbox.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldListenToGesturesAsync()
        {
            // given
            Action inputGestureHandler = () => { };

            // when
            await this.mapOrchestrationService.ListenToGesturesAsync(
                inputGestureHandler,
                TestContext.Current.CancellationToken);

            // then
            this.sceneServiceMock.Verify(service =>
                service.ListenToGesturesAsync(inputGestureHandler, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
