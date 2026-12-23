// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes.Exceptions;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveStyleByTypeIfNoStyleHasTypeAndLogItAsync()
        {
            // given
            SetupStyles(CreateMapStyle(MapStyleType.Streets));

            var notSupportedSceneException =
                new NotSupportedSceneException(
                    message: "Style type Terrain is not supported, no style of the renderer has it.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: notSupportedSceneException);

            // when
            ValueTask<MapStyle> retrieveStyleByTypeTask =
                this.sceneService.RetrieveStyleByTypeAsync(
                    MapStyleType.Terrain,
                    TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    retrieveStyleByTypeTask.AsTask);

            // then
            actualSceneValidationException.Should().BeEquivalentTo(
                expectedSceneValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneValidationException))),
                        Times.Once);

            VerifyStylesRead();
            VerifyNoOtherCalls();
        }
    }
}
