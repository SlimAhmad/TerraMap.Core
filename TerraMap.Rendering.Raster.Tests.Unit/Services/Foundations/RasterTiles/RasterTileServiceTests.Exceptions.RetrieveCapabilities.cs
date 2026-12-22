// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.Raster.Models.Services.Foundations.RasterTiles.Exceptions;
using Xeptions;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.RasterTiles
{
    public partial class RasterTileServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveTileCapabilitiesIfCancellationRequestedAsync()
        {
            // given
            string someId = GetRandomString();
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<TileCapabilities> retrieveTileCapabilitiesTask =
                this.rasterTileService.RetrieveTileCapabilitiesAsync(
                    someId,
                    canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(retrieveTileCapabilitiesTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task
            ShouldThrowDependencyValidationExceptionOnRetrieveTileCapabilitiesIfClientIsNotFoundAndLogItAsync(
            )
        {
            // given
            string someId = GetRandomString();
            var keyNotFoundException = new KeyNotFoundException();

            this.rasterTileBrokerMock.Setup(broker =>
                broker.GetMapCapabilitiesAsync(someId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(keyNotFoundException);

            var notFoundRasterTileSourceException =
                new NotFoundRasterTileSourceException(
                    message: "Could not find a client for the raster source, " +
                        "add one to the renderer configuration under the id of the source.",
                    innerException: keyNotFoundException,
                    data: keyNotFoundException.Data);

            var expectedRasterTileDependencyValidationException =
                new RasterTileDependencyValidationException(
                    message: "Raster tile dependency validation error occurred, fix the errors and try again.",
                    innerException: notFoundRasterTileSourceException);

            // when
            ValueTask<TileCapabilities> retrieveTileCapabilitiesTask =
                this.rasterTileService.RetrieveTileCapabilitiesAsync(
                    someId,
                    TestContext.Current.CancellationToken);

            RasterTileDependencyValidationException actualRasterTileDependencyValidationException =
                await Assert.ThrowsAsync<RasterTileDependencyValidationException>(
                    retrieveTileCapabilitiesTask.AsTask);

            // then
            actualRasterTileDependencyValidationException.Should().BeEquivalentTo(
                expectedRasterTileDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRasterTileDependencyValidationException))),
                        Times.Once);

            VerifyCapabilitiesRequest();

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveTileCapabilitiesIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            string someId = GetRandomString();

            this.rasterTileBrokerMock.Setup(broker =>
                broker.GetMapCapabilitiesAsync(someId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            var expectedRasterTileDependencyException =
                new RasterTileDependencyException(
                    message: "Raster tile dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            // when
            ValueTask<TileCapabilities> retrieveTileCapabilitiesTask =
                this.rasterTileService.RetrieveTileCapabilitiesAsync(
                    someId,
                    TestContext.Current.CancellationToken);

            RasterTileDependencyException actualRasterTileDependencyException =
                await Assert.ThrowsAsync<RasterTileDependencyException>(
                    retrieveTileCapabilitiesTask.AsTask);

            // then
            actualRasterTileDependencyException.Should().BeEquivalentTo(
                expectedRasterTileDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRasterTileDependencyException))),
                        Times.Once);

            VerifyCapabilitiesRequest();

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveTileCapabilitiesIfTimeoutOccursAndLogItAsync(
            )
        {
            // given
            string someId = GetRandomString();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            this.rasterTileBrokerMock.Setup(broker =>
                broker.GetMapCapabilitiesAsync(someId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(new OperationCanceledException());

            var timeoutRasterTileException =
                new TimeoutRasterTileException(
                    message: "Failed raster tile timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedRasterTileDependencyException =
                new RasterTileDependencyException(
                    message: "Raster tile dependency error occurred, contact support.",
                    innerException: timeoutRasterTileException);

            // when
            ValueTask<TileCapabilities> retrieveTileCapabilitiesTask =
                this.rasterTileService.RetrieveTileCapabilitiesAsync(
                    someId,
                    TestContext.Current.CancellationToken);

            RasterTileDependencyException actualRasterTileDependencyException =
                await Assert.ThrowsAsync<RasterTileDependencyException>(
                    retrieveTileCapabilitiesTask.AsTask);

            // then
            actualRasterTileDependencyException.Should().BeEquivalentTo(
                expectedRasterTileDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRasterTileDependencyException))),
                        Times.Once);

            VerifyCapabilitiesRequest();

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveTileCapabilitiesIfServiceErrorOccursAndLogItAsync(
            )
        {
            // given
            string someId = GetRandomString();
            var serviceException = new Exception(GetRandomString());

            this.rasterTileBrokerMock.Setup(broker =>
                broker.GetMapCapabilitiesAsync(someId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            var failedRasterTileServiceException =
                new FailedRasterTileServiceException(
                    message: "Failed raster tile service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedRasterTileServiceException =
                new RasterTileServiceException(
                    message: "Raster tile service error occurred, contact support.",
                    innerException: failedRasterTileServiceException);

            // when
            ValueTask<TileCapabilities> retrieveTileCapabilitiesTask =
                this.rasterTileService.RetrieveTileCapabilitiesAsync(
                    someId,
                    TestContext.Current.CancellationToken);

            RasterTileServiceException actualRasterTileServiceException =
                await Assert.ThrowsAsync<RasterTileServiceException>(
                    retrieveTileCapabilitiesTask.AsTask);

            // then
            actualRasterTileServiceException.Should().BeEquivalentTo(
                expectedRasterTileServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRasterTileServiceException))),
                        Times.Once);

            VerifyCapabilitiesRequest();

            VerifyNoOtherCalls();
        }
    }
}
