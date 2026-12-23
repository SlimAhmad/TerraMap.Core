// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Renderers;

namespace TerraMap.Blazor.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldFollowFeatureAsync()
        {
            // given
            string inputId = GetRandomString();
            string inputMapFeatureId = GetRandomString();
            FeatureCamera inputFeatureCamera = CreateRandomFeatureCamera();
            SetupMapIsCreated();

            // when
            await this.sceneService.FollowFeatureAsync(
                inputId,
                inputMapFeatureId,
                inputFeatureCamera,
                TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();

            this.webMapBrokerMock.Verify(broker =>
                broker.UpdateFollowedFeatureAsync(
                    inputId,
                    inputMapFeatureId,
                    inputFeatureCamera,
                    TestContext.Current.CancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
