// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Surfaces
{
    public partial class SurfaceServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveSceneImageAsync()
        {
            // given
            MapImage inputMapImage = CreateRandomMapImage();
            var decodedSceneImage = new SceneImage();

            this.surfaceBrokerMock.Setup(broker =>
                broker.DecodeImageAsync(inputMapImage.Content))
                    .ReturnsAsync(decodedSceneImage);

            // when
            SceneImage actualSceneImage = await this.surfaceService.RetrieveSceneImageAsync(
                inputMapImage,
                TestContext.Current.CancellationToken);

            // then
            actualSceneImage.Should().BeSameAs(decodedSceneImage);
            actualSceneImage.Id.Should().Be(inputMapImage.Id);
            actualSceneImage.PixelRatio.Should().Be(inputMapImage.PixelRatio);
            VerifyDecode(inputMapImage.Content);
            VerifyNoOtherCalls();
        }
    }
}
