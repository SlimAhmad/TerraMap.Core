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
        public async Task ShouldModifyCameraByRotationAsync()
        {
            // given
            var inputPoint = new ScreenPoint(X: GetRandomNumber(), Y: GetRandomNumber());
            double inputBearingDelta = GetRandomNumber();
            MapCamera expectedMapCamera = CreateRandomMapCamera();
            SetupMapIsCreated();
            SetupCamera(expectedMapCamera);

            // when
            MapCamera actualMapCamera = await this.sceneService.ModifyCameraByRotationAsync(
                inputPoint,
                inputBearingDelta,
                TestContext.Current.CancellationToken);

            // then
            actualMapCamera.Should().BeSameAs(expectedMapCamera);
            VerifyMapIsCreatedRead();

            this.mapLibreBrokerMock.Verify(broker =>
                broker.UpdateCameraByRotationAsync(inputPoint, inputBearingDelta),
                    Times.Once);

            VerifyCameraRead();
            VerifyNoOtherCalls();
        }
    }
}
