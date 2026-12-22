// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldModifyCameraByPanAsync()
        {
            // given
            double inputDeltaX = GetRandomNumber();
            double inputDeltaY = GetRandomNumber();
            MapCamera expectedMapCamera = CreateRandomMapCamera();
            SetupMapIsCreated();
            SetupCamera(expectedMapCamera);

            // when
            MapCamera actualMapCamera = await this.sceneService.ModifyCameraByPanAsync(
                inputDeltaX,
                inputDeltaY,
                TestContext.Current.CancellationToken);

            // then
            actualMapCamera.Should().BeSameAs(expectedMapCamera);
            VerifyMapIsCreatedRead();

            this.mapLibreBrokerMock.Verify(broker =>
                broker.UpdateCameraByPanAsync(inputDeltaX, inputDeltaY),
                    Times.Once);

            VerifyCameraRead();
            VerifyNoOtherCalls();
        }
    }
}
