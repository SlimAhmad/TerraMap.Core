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
using TerraMap.Core.Models.Clients.Tiles.Exceptions;
using TerraMap.Rendering.Raster.Models.Services.Foundations.RasterTiles.Exceptions;
using Xeptions;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.RasterTiles
{
    public partial class RasterTileServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveTileIfCancellationRequestedAsync()
        {
            // given
            string someId = GetRandomString();
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.rasterTileService.RetrieveTileAsync(
                    someId,
                    someTileCoordinate,
                    canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(retrieveTileTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveTileIfClientIsNotFoundAndLogItAsync(
            )
        {
            // given
            string someId = GetRandomString();
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();
            var keyNotFoundException = new KeyNotFoundException();

            this.rasterTileBrokerMock.Setup(broker =>
                broker.GetTileAsync(someId, someTileCoordinate, It.IsAny<CancellationToken>()))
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
            ValueTask<Tile> retrieveTileTask =
                this.rasterTileService.RetrieveTileAsync(
                    someId,
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            RasterTileDependencyValidationException actualRasterTileDependencyValidationException =
                await Assert.ThrowsAsync<RasterTileDependencyValidationException>(
                    retrieveTileTask.AsTask);

            // then
            actualRasterTileDependencyValidationException.Should().BeEquivalentTo(
                expectedRasterTileDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRasterTileDependencyValidationException))),
                        Times.Once);

            VerifyTileRequest();

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveTileIfValidationErrorOccursAndLogItAsync(
            )
        {
            // given
            string someId = GetRandomString();
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();
            var innerException = new Xeption(GetRandomString());

            var tileClientValidationException =
                new TileClientValidationException(GetRandomString(), innerException, innerException.Data);

            this.rasterTileBrokerMock.Setup(broker =>
                broker.GetTileAsync(someId, someTileCoordinate, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(tileClientValidationException);

            var expectedRasterTileDependencyValidationException =
                new RasterTileDependencyValidationException(
                    message: "Raster tile dependency validation error occurred, fix the errors and try again.",
                    innerException: innerException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.rasterTileService.RetrieveTileAsync(
                    someId,
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            RasterTileDependencyValidationException actualRasterTileDependencyValidationException =
                await Assert.ThrowsAsync<RasterTileDependencyValidationException>(
                    retrieveTileTask.AsTask);

            // then
            actualRasterTileDependencyValidationException.Should().BeEquivalentTo(
                expectedRasterTileDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRasterTileDependencyValidationException))),
                        Times.Once);

            VerifyTileRequest();

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveTileIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            string someId = GetRandomString();
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();

            this.rasterTileBrokerMock.Setup(broker =>
                broker.GetTileAsync(someId, someTileCoordinate, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            var expectedRasterTileDependencyException =
                new RasterTileDependencyException(
                    message: "Raster tile dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.rasterTileService.RetrieveTileAsync(
                    someId,
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            RasterTileDependencyException actualRasterTileDependencyException =
                await Assert.ThrowsAsync<RasterTileDependencyException>(
                    retrieveTileTask.AsTask);

            // then
            actualRasterTileDependencyException.Should().BeEquivalentTo(
                expectedRasterTileDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRasterTileDependencyException))),
                        Times.Once);

            VerifyTileRequest();

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveTileIfTimeoutOccursAndLogItAsync()
        {
            // given
            string someId = GetRandomString();
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            this.rasterTileBrokerMock.Setup(broker =>
                broker.GetTileAsync(someId, someTileCoordinate, It.IsAny<CancellationToken>()))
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
            ValueTask<Tile> retrieveTileTask =
                this.rasterTileService.RetrieveTileAsync(
                    someId,
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            RasterTileDependencyException actualRasterTileDependencyException =
                await Assert.ThrowsAsync<RasterTileDependencyException>(
                    retrieveTileTask.AsTask);

            // then
            actualRasterTileDependencyException.Should().BeEquivalentTo(
                expectedRasterTileDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRasterTileDependencyException))),
                        Times.Once);

            VerifyTileRequest();

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveTileIfServiceErrorOccursAndLogItAsync(
            )
        {
            // given
            string someId = GetRandomString();
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();
            var serviceException = new Exception(GetRandomString());

            this.rasterTileBrokerMock.Setup(broker =>
                broker.GetTileAsync(someId, someTileCoordinate, It.IsAny<CancellationToken>()))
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
            ValueTask<Tile> retrieveTileTask =
                this.rasterTileService.RetrieveTileAsync(
                    someId,
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            RasterTileServiceException actualRasterTileServiceException =
                await Assert.ThrowsAsync<RasterTileServiceException>(
                    retrieveTileTask.AsTask);

            // then
            actualRasterTileServiceException.Should().BeEquivalentTo(
                expectedRasterTileServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedRasterTileServiceException))),
                        Times.Once);

            VerifyTileRequest();

            VerifyNoOtherCalls();
        }
    }
}
