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
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.MapTiles.Exceptions;
using Xeptions;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.MapTiles
{
    public partial class MapTileServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveTileCapabilitiesIfCancellationRequestedAsync()
        {
            // given
            string someId = GetRandomString();
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<TileCapabilities> retrieveTileCapabilitiesTask =
                this.mapTileService.RetrieveTileCapabilitiesAsync(
                    someId,
                    canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(retrieveTileCapabilitiesTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task
            ShouldThrowDependencyValidationExceptionOnRetrieveTileCapabilitiesIfClientIsNotFoundAndLogItAsync()
        {
            // given
            string someId = GetRandomString();
            var keyNotFoundException = new KeyNotFoundException();

            this.mapTileBrokerMock.Setup(broker =>
                broker.GetMapCapabilitiesAsync(someId, It.IsAny<CancellationToken>()))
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
            ValueTask<TileCapabilities> retrieveTileCapabilitiesTask =
                this.mapTileService.RetrieveTileCapabilitiesAsync(
                    someId,
                    TestContext.Current.CancellationToken);

            MapTileDependencyValidationException actualMapTileDependencyValidationException =
                await Assert.ThrowsAsync<MapTileDependencyValidationException>(
                    retrieveTileCapabilitiesTask.AsTask);

            // then
            actualMapTileDependencyValidationException.Should().BeEquivalentTo(
                expectedMapTileDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapTileDependencyValidationException))),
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

            this.mapTileBrokerMock.Setup(broker =>
                broker.GetMapCapabilitiesAsync(someId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            var expectedMapTileDependencyException =
                new MapTileDependencyException(
                    message: "Map tile dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            // when
            ValueTask<TileCapabilities> retrieveTileCapabilitiesTask =
                this.mapTileService.RetrieveTileCapabilitiesAsync(
                    someId,
                    TestContext.Current.CancellationToken);

            MapTileDependencyException actualMapTileDependencyException =
                await Assert.ThrowsAsync<MapTileDependencyException>(
                    retrieveTileCapabilitiesTask.AsTask);

            // then
            actualMapTileDependencyException.Should().BeEquivalentTo(
                expectedMapTileDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapTileDependencyException))),
                        Times.Once);

            VerifyCapabilitiesRequest();

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveTileCapabilitiesIfTimeoutOccursAndLogItAsync()
        {
            // given
            string someId = GetRandomString();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            this.mapTileBrokerMock.Setup(broker =>
                broker.GetMapCapabilitiesAsync(someId, It.IsAny<CancellationToken>()))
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
            ValueTask<TileCapabilities> retrieveTileCapabilitiesTask =
                this.mapTileService.RetrieveTileCapabilitiesAsync(
                    someId,
                    TestContext.Current.CancellationToken);

            MapTileDependencyException actualMapTileDependencyException =
                await Assert.ThrowsAsync<MapTileDependencyException>(
                    retrieveTileCapabilitiesTask.AsTask);

            // then
            actualMapTileDependencyException.Should().BeEquivalentTo(
                expectedMapTileDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapTileDependencyException))),
                        Times.Once);

            VerifyCapabilitiesRequest();

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveTileCapabilitiesIfServiceErrorOccursAndLogItAsync()
        {
            // given
            string someId = GetRandomString();
            var serviceException = new Exception(GetRandomString());

            this.mapTileBrokerMock.Setup(broker =>
                broker.GetMapCapabilitiesAsync(someId, It.IsAny<CancellationToken>()))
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
            ValueTask<TileCapabilities> retrieveTileCapabilitiesTask =
                this.mapTileService.RetrieveTileCapabilitiesAsync(
                    someId,
                    TestContext.Current.CancellationToken);

            MapTileServiceException actualMapTileServiceException =
                await Assert.ThrowsAsync<MapTileServiceException>(
                    retrieveTileCapabilitiesTask.AsTask);

            // then
            actualMapTileServiceException.Should().BeEquivalentTo(
                expectedMapTileServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapTileServiceException))),
                        Times.Once);

            VerifyCapabilitiesRequest();

            VerifyNoOtherCalls();
        }
    }
}
