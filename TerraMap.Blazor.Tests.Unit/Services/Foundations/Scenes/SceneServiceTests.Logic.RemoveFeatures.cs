// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldRemoveFeaturesByIdsAsync()
        {
            // given
            SceneSource sceneSource = CreateRandomSceneSource();
            string inputId = sceneSource.Source.Id;
            List<string> inputMapFeatureIds = [GetRandomString()];
            SetupMapIsCreated();
            SetupSources(sceneSource);

            // when
            await this.sceneService.RemoveFeaturesByIdsAsync(
                inputId,
                inputMapFeatureIds,
                TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();
            VerifySourcesRead();

            this.webMapBrokerMock.Verify(broker =>
                broker.DeleteFeaturesByIdsAsync(
                    inputId,
                    inputMapFeatureIds,
                    TestContext.Current.CancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
