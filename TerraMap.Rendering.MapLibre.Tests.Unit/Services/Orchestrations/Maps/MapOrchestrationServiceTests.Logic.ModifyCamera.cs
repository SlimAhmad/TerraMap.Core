// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldModifyCameraAsync()
        {
            // given
            var inputMapCamera = new MapCamera();
            var inputCameraTransition = new CameraTransition();
            var expectedMapCamera = new MapCamera();

            this.sceneServiceMock.Setup(service =>
                service.ModifyCameraAsync(
                    inputMapCamera,
                    inputCameraTransition,
                    TestContext.Current.CancellationToken))
                    .ReturnsAsync(expectedMapCamera);

            // when
            MapCamera actualMapCamera = await this.mapOrchestrationService.ModifyCameraAsync(
                inputMapCamera,
                inputCameraTransition,
                TestContext.Current.CancellationToken);

            // then
            actualMapCamera.Should().BeSameAs(expectedMapCamera);

            this.sceneServiceMock.Verify(service =>
                service.ModifyCameraAsync(
                    inputMapCamera,
                    inputCameraTransition,
                    TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
