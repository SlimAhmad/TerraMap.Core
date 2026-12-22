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
        [Fact]
        public async Task ShouldCreateMapOnAddStateAsync()
        {
            // given
            MapState inputMapState = CreateRandomMapState();

            // when
            await this.sceneService.AddStateAsync(inputMapState, TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();

            this.mapLibreBrokerMock.Verify(broker =>
                broker.InsertMapAsync(It.Is(SameAs(inputMapState.Viewport))),
                    Times.Once);

            VerifyStateUpdate(inputMapState.Constraints, inputMapState.Padding, inputMapState.Camera);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldKeepMapOnAddStateIfMapIsCreatedAsync()
        {
            // given
            MapState inputMapState = CreateRandomMapState();
            inputMapState.Padding = null;
            inputMapState.Constraints = null;
            SetupMapIsCreated();

            var defaultConstraints = new CameraConstraints
            {
                MaximumZoom = 22,
                MaximumPitch = 60
            };

            // when
            await this.sceneService.AddStateAsync(inputMapState, TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();

            this.mapLibreBrokerMock.Verify(broker =>
                broker.UpdateViewportAsync(It.Is(SameAs(inputMapState.Viewport))),
                    Times.Once);

            VerifyStateUpdate(defaultConstraints, new MapPadding(), inputMapState.Camera);
            VerifyNoOtherCalls();
        }

        private void VerifyStateUpdate(
            CameraConstraints expectedConstraints,
            MapPadding expectedPadding,
            MapCamera expectedCamera)
        {
            this.mapLibreBrokerMock.Verify(broker => broker.UpdateStyleAsync(), Times.Once);

            this.mapLibreBrokerMock.Verify(broker =>
                broker.UpdateLimitsAsync(It.Is(SameAs(expectedConstraints)), It.Is(SameAs(expectedPadding))),
                    Times.Once);

            this.mapLibreBrokerMock.Verify(broker =>
                broker.UpdateCameraAsync(expectedCamera, It.Is(SameAs(new CameraTransition()))),
                    Times.Once);
        }
    }
}
