// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces.Exceptions;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Surfaces
{
    public partial class SurfaceServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyTileImageAsFailedIfTileImageIsNullAndLogItAsync(
            )
        {
            // given
            TileImage noTileImage = null;

            var nullSurfaceException =
                new NullSurfaceException(
                    message: "Tile image is null.");

            var expectedSurfaceValidationException =
                new SurfaceValidationException(
                    message: "Surface validation error occurred, fix the errors and try again.",
                    innerException: nullSurfaceException);

            // when
            ValueTask modifyTileImageAsFailedTask =
                this.surfaceService.ModifyTileImageAsFailedAsync(
                    noTileImage,
                    TestContext.Current.CancellationToken);

            SurfaceValidationException actualSurfaceValidationException =
                await Assert.ThrowsAsync<SurfaceValidationException>(
                    modifyTileImageAsFailedTask.AsTask);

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
