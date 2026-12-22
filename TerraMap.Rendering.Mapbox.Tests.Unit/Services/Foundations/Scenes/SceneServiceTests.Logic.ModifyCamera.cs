// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.Mapbox.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldModifyCameraAsync()
        {
            // given
            MapCamera inputMapCamera = CreateRandomMapCamera();

            var inputCameraTransition = new CameraTransition
            {
                Type = CameraTransitionType.Fly,
                Duration = TimeSpan.FromSeconds(1)
            };

            MapCamera expectedMapCamera = CreateRandomMapCamera();
            SetupMapIsCreated();
            SetupCamera(expectedMapCamera);

            // when
            MapCamera actualMapCamera = await this.sceneService.ModifyCameraAsync(
                inputMapCamera,
                inputCameraTransition,
                TestContext.Current.CancellationToken);

            // then
            actualMapCamera.Should().BeSameAs(expectedMapCamera);
            VerifyMapIsCreatedRead();

            this.mapboxBrokerMock.Verify(broker =>
                broker.UpdateCameraAsync(inputMapCamera, inputCameraTransition, TestContext.Current.CancellationToken),
                    Times.Once);

            VerifyCameraRead();
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldJumpOnModifyCameraIfCameraTransitionIsNullAsync()
        {
            // given
            MapCamera inputMapCamera = CreateRandomMapCamera();
            CameraTransition noCameraTransition = null;
            SetupMapIsCreated();

            // when
            await this.sceneService.ModifyCameraAsync(
                inputMapCamera,
                noCameraTransition,
                TestContext.Current.CancellationToken);

            // then
            this.mapboxBrokerMock.Verify(broker =>
                broker.UpdateCameraAsync(
                    inputMapCamera,
                    It.Is(SameAs(new CameraTransition())),
                    TestContext.Current.CancellationToken),
                        Times.Once);
        }
    }
}
