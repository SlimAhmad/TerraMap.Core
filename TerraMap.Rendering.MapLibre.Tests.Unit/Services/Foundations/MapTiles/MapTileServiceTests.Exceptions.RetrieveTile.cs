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
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.MapTiles.Exceptions;
using Xeptions;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.MapTiles
{
    public partial class MapTileServiceTests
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
                this.mapTileService.RetrieveTileAsync(
                    someId,
                    someTileCoordinate,
                    canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(retrieveTileTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveTileIfClientIsNotFoundAndLogItAsync()
        {
            // given
            string someId = GetRandomString();
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();
            var keyNotFoundException = new KeyNotFoundException();

            this.mapTileBrokerMock.Setup(broker =>
                broker.GetTileAsync(someId, someTileCoordinate, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(keyNotFoundException);

            var notFoundMapTileSourceException =
                new NotFoundMapTileSourceException(
                    message: "Could not find a client for the tile source, " +
                        "add one to the renderer configuration under the id of the source.",
                    innerException: keyNotFoundException,
                    data: keyNotFoundException.Data);

            var expectedMapTileDependencyValidationException =
                new MapTileDependencyValidationException(
                    message: "Map tile dependency validation error occurred, fix the errors and try again.",
                    innerException: notFoundMapTileSourceException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.mapTileService.RetrieveTileAsync(
                    someId,
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            MapTileDependencyValidationException actualMapTileDependencyValidationException =
                await Assert.ThrowsAsync<MapTileDependencyValidationException>(
                    retrieveTileTask.AsTask);

            // then
            actualMapTileDependencyValidationException.Should().BeEquivalentTo(
                expectedMapTileDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapTileDependencyValidationException))),
                        Times.Once);

            VerifyTileRequest();

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveTileIfValidationErrorOccursAndLogItAsync()
        {
            // given
            string someId = GetRandomString();
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();
            var innerException = new Xeption(GetRandomString());

            var tileClientValidationException =
                new TileClientValidationException(GetRandomString(), innerException, innerException.Data);

            this.mapTileBrokerMock.Setup(broker =>
                broker.GetTileAsync(someId, someTileCoordinate, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(tileClientValidationException);

            var expectedMapTileDependencyValidationException =
                new MapTileDependencyValidationException(
                    message: "Map tile dependency validation error occurred, fix the errors and try again.",
                    innerException: innerException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.mapTileService.RetrieveTileAsync(
                    someId,
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            MapTileDependencyValidationException actualMapTileDependencyValidationException =
                await Assert.ThrowsAsync<MapTileDependencyValidationException>(
                    retrieveTileTask.AsTask);

            // then
            actualMapTileDependencyValidationException.Should().BeEquivalentTo(
                expectedMapTileDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapTileDependencyValidationException))),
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

            this.mapTileBrokerMock.Setup(broker =>
                broker.GetTileAsync(someId, someTileCoordinate, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            var expectedMapTileDependencyException =
                new MapTileDependencyException(
                    message: "Map tile dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.mapTileService.RetrieveTileAsync(
                    someId,
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            MapTileDependencyException actualMapTileDependencyException =
                await Assert.ThrowsAsync<MapTileDependencyException>(
                    retrieveTileTask.AsTask);

            // then
            actualMapTileDependencyException.Should().BeEquivalentTo(
                expectedMapTileDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapTileDependencyException))),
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

            this.mapTileBrokerMock.Setup(broker =>
                broker.GetTileAsync(someId, someTileCoordinate, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(new OperationCanceledException());

            var timeoutMapTileException =
                new TimeoutMapTileException(
                    message: "Failed map tile timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedMapTileDependencyException =
                new MapTileDependencyException(
                    message: "Map tile dependency error occurred, contact support.",
                    innerException: timeoutMapTileException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.mapTileService.RetrieveTileAsync(
                    someId,
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            MapTileDependencyException actualMapTileDependencyException =
                await Assert.ThrowsAsync<MapTileDependencyException>(
                    retrieveTileTask.AsTask);

            // then
            actualMapTileDependencyException.Should().BeEquivalentTo(
                expectedMapTileDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapTileDependencyException))),
                        Times.Once);

            VerifyTileRequest();

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveTileIfServiceErrorOccursAndLogItAsync()
        {
            // given
            string someId = GetRandomString();
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();
            var serviceException = new Exception(GetRandomString());

            this.mapTileBrokerMock.Setup(broker =>
                broker.GetTileAsync(someId, someTileCoordinate, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            var failedMapTileServiceException =
                new FailedMapTileServiceException(
                    message: "Failed map tile service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedMapTileServiceException =
                new MapTileServiceException(
                    message: "Map tile service error occurred, contact support.",
                    innerException: failedMapTileServiceException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.mapTileService.RetrieveTileAsync(
                    someId,
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            MapTileServiceException actualMapTileServiceException =
                await Assert.ThrowsAsync<MapTileServiceException>(
                    retrieveTileTask.AsTask);

            // then
            actualMapTileServiceException.Should().BeEquivalentTo(
                expectedMapTileServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapTileServiceException))),
                        Times.Once);

            VerifyTileRequest();

            VerifyNoOtherCalls();
        }
    }
}
