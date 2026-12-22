// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Theory]
        [InlineData(800, 600, 800, 600)]
        [InlineData(800.2, 599.5, 801, 600)]
        [InlineData(0, 0, 1, 1)]
        public async Task ShouldModifyViewportWithWholePixelsAsync(
            double width,
            double height,
            double expectedWidth,
            double expectedHeight)
        {
            // given
            var inputMapViewport = new MapViewport
            {
                Width = width,
                Height = height,
                PixelRatio = 1.5
            };

            var expectedMapViewport = new MapViewport
            {
                Width = expectedWidth,
                Height = expectedHeight,
                PixelRatio = 1.5
            };

            SetupMapIsCreated();

            // when
            await this.sceneService.ModifyViewportAsync(inputMapViewport, TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();

            this.mapLibreBrokerMock.Verify(broker =>
                broker.UpdateViewportAsync(It.Is(SameAs(expectedMapViewport))),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
