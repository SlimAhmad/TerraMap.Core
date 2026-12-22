// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Surfaces.Exceptions;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Surfaces
{
    public partial class SurfaceServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyFrameIfSceneImageIsNullAndLogItAsync()
        {
            // given
            SceneImage noSceneImage = null;

            var nullSurfaceException =
                new NullSurfaceException(
                    message: "Frame is null.");

            var expectedSurfaceValidationException =
                new SurfaceValidationException(
                    message: "Surface validation error occurred, fix the errors and try again.",
                    innerException: nullSurfaceException);

            // when
            ValueTask modifyFrameTask =
                this.surfaceService.ModifyFrameAsync(noSceneImage, TestContext.Current.CancellationToken);

            SurfaceValidationException actualSurfaceValidationException =
                await Assert.ThrowsAsync<SurfaceValidationException>(
                    modifyFrameTask.AsTask);

            // then
            actualSurfaceValidationException.Should().BeEquivalentTo(
                expectedSurfaceValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSurfaceValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
