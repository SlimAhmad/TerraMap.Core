// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Skia.Models.Renderers;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldModifyCameraByZoomAsync()
        {
            // given
            var inputPoint = new ScreenPoint(X: GetRandomNumber(), Y: GetRandomNumber());
            double inputZoomDelta = GetRandomNumber();
            MapCamera expectedMapCamera = CreateRandomMapCamera();
            SetupMapIsCreated();
            SetupCamera(expectedMapCamera);

            // when
            MapCamera actualMapCamera = await this.sceneService.ModifyCameraByZoomAsync(
                inputPoint,
                inputZoomDelta,
                TestContext.Current.CancellationToken);

            // then
            actualMapCamera.Should().BeSameAs(expectedMapCamera);
            VerifyMapIsCreatedRead();

            this.mapLibreBrokerMock.Verify(broker =>
                broker.UpdateCameraByZoomAsync(inputPoint, inputZoomDelta),
                    Times.Once);

            VerifyCameraRead();
            VerifyNoOtherCalls();
        }
    }
}
