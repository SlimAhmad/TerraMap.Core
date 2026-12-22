// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveFrameAsync()
        {
            // given
            SceneImage expectedSceneImage = CreateRandomSceneImage();
            SetupMapIsCreated();

            this.mapLibreBrokerMock.Setup(broker =>
                broker.SelectFrameAsync(TestContext.Current.CancellationToken))
                    .ReturnsAsync(expectedSceneImage);

            // when
            SceneImage actualSceneImage =
                await this.sceneService.RetrieveFrameAsync(TestContext.Current.CancellationToken);

            // then
            actualSceneImage.Should().BeSameAs(expectedSceneImage);
            VerifyMapIsCreatedRead();

            this.mapLibreBrokerMock.Verify(broker =>
                broker.SelectFrameAsync(TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
