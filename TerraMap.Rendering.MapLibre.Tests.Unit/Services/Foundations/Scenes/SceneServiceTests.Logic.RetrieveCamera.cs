// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveCameraAsync()
        {
            // given
            MapCamera expectedMapCamera = CreateRandomMapCamera();
            SetupMapIsCreated();

            this.mapLibreBrokerMock.Setup(broker =>
                broker.SelectCameraAsync())
                    .ReturnsAsync(expectedMapCamera);

            // when
            MapCamera actualMapCamera =
                await this.sceneService.RetrieveCameraAsync(TestContext.Current.CancellationToken);

            // then
            actualMapCamera.Should().BeSameAs(expectedMapCamera);
            VerifyMapIsCreatedRead();

            this.mapLibreBrokerMock.Verify(broker =>
                broker.SelectCameraAsync(),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
