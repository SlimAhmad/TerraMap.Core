// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using SkiaSharp;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Surfaces.Exceptions;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Surfaces
{
    public partial class SurfaceServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnDrawFrameIfCanvasIsNullAndLogItAsync()
        {
            // given
            SKCanvas noCanvas = null;

            var nullSurfaceException =
                new NullSurfaceException(
                    message: "Canvas is null.");

            var expectedSurfaceValidationException =
                new SurfaceValidationException(
                    message: "Surface validation error occurred, fix the errors and try again.",
                    innerException: nullSurfaceException);

            // when
            ValueTask drawFrameTask =
                this.surfaceService.DrawFrameAsync(noCanvas, TestContext.Current.CancellationToken);

            SurfaceValidationException actualSurfaceValidationException =
                await Assert.ThrowsAsync<SurfaceValidationException>(
                    drawFrameTask.AsTask);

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
