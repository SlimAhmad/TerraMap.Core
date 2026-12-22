// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.Skia.Models.Renderers;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveFeatureByPointAsync()
        {
            // given
            var inputScreenPoint = new ScreenPoint(X: 1, Y: 2);
            var expectedSceneFeature = new SceneFeature();

            this.sceneServiceMock.Setup(service =>
                service.RetrieveFeatureByPointAsync(inputScreenPoint, TestContext.Current.CancellationToken))
                    .ReturnsAsync(expectedSceneFeature);

            // when
            SceneFeature actualSceneFeature = await this.mapOrchestrationService.RetrieveFeatureByPointAsync(
                inputScreenPoint,
                TestContext.Current.CancellationToken);

            // then
            actualSceneFeature.Should().BeSameAs(expectedSceneFeature);

            this.sceneServiceMock.Verify(service =>
                service.RetrieveFeatureByPointAsync(inputScreenPoint, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
