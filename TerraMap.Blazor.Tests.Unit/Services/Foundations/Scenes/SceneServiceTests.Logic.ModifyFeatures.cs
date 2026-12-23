// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Renderers;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldModifyFeaturesAsync()
        {
            // given
            SceneSource sceneSource = CreateRandomSceneSource();
            string inputId = sceneSource.Source.Id;
            List<MapFeature> inputMapFeatures = [CreateRandomMapFeature(CreateRandomCoordinate())];
            FeatureTransition inputFeatureTransition = CreateRandomFeatureTransition();
            SetupMapIsCreated();
            SetupSources(sceneSource);

            // when
            await this.sceneService.ModifyFeaturesAsync(
                inputId,
                inputMapFeatures,
                inputFeatureTransition,
                TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();
            VerifySourcesRead();

            this.webMapBrokerMock.Verify(broker =>
                broker.UpdateFeaturesAsync(
                    inputId,
                    inputMapFeatures,
                    inputFeatureTransition,
                    TestContext.Current.CancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
