// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Orchestrations.Maps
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
