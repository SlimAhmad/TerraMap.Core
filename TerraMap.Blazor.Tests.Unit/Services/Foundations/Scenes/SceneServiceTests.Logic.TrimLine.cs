// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Moq;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldTrimLineAsync()
        {
            // given
            SceneSource sceneSource = CreateRandomSceneSource();
            string inputId = sceneSource.Source.Id;
            string inputMapFeatureId = GetRandomString();
            double inputFraction = 0.5;
            TimeSpan inputDuration = TimeSpan.FromSeconds(1);
            SetupMapIsCreated();
            SetupSources(sceneSource);

            // when
            await this.sceneService.TrimLineAsync(
                inputId,
                inputMapFeatureId,
                inputFraction,
                inputDuration,
                TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();
            VerifySourcesRead();

            this.webMapBrokerMock.Verify(broker =>
                broker.UpdateLineStartAsync(
                    inputId,
                    inputMapFeatureId,
                    inputFraction,
                    inputDuration,
                    TestContext.Current.CancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
