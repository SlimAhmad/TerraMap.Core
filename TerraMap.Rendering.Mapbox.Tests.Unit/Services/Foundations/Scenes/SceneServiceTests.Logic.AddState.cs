// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Moq;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.Mapbox.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldAddStateAsync()
        {
            // given
            MapState inputMapState = CreateRandomMapState();

            // when
            await this.sceneService.AddStateAsync(inputMapState, TestContext.Current.CancellationToken);

            // then
            VerifyMapIsCreatedRead();
            VerifyMapInsert(inputMapState.Camera, inputMapState.Constraints, inputMapState.Padding);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldReplaceMapOnAddStateIfMapIsCreatedAsync()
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

            this.mapboxBrokerMock.Verify(broker =>
                broker.DeleteMapAsync(TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyMapInsert(inputMapState.Camera, defaultConstraints, new MapPadding());
            VerifyNoOtherCalls();
        }

        private void VerifyMapInsert(
            MapCamera expectedCamera,
            CameraConstraints expectedConstraints,
            MapPadding expectedPadding)
        {
            this.mapboxBrokerMock.Verify(broker =>
                broker.InsertMapAsync(
                    expectedCamera,
                    It.Is(SameAs(expectedConstraints)),
                    It.Is(SameAs(expectedPadding)),
                    TestContext.Current.CancellationToken),
                        Times.Once);
        }
    }
}
