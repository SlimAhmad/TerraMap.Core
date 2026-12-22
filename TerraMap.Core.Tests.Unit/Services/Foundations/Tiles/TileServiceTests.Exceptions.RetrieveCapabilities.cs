// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Foundations.Tiles.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.Tiles
{
    public partial class TileServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveCapabilitiesIfTimeoutOccursAndLogItAsync()
        {
            // given
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutTileException =
                new TimeoutTileException(
                    message: "Failed tile timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedTileDependencyException =
                new TileDependencyException(
                    message: "Tile dependency error occurred, contact support.",
                    innerException: timeoutTileException);

            this.tileBrokerMock.Setup(broker =>
                broker.GetTileCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<TileCapabilities> retrieveTileCapabilitiesTask =
                this.tileService.RetrieveTileCapabilitiesAsync(
                    TestContext.Current.CancellationToken);

            TileDependencyException actualTileDependencyException =
                await Assert.ThrowsAsync<TileDependencyException>(
                    retrieveTileCapabilitiesTask.AsTask);

            // then
            actualTileDependencyException.Should().BeEquivalentTo(
                expectedTileDependencyException);

            this.tileBrokerMock.Verify(broker =>
                broker.GetTileCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTileDependencyException))),
                        Times.Once);

            this.tileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveCapabilitiesAsync()
        {
            // given
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<TileCapabilities> retrieveTileCapabilitiesTask =
                this.tileService.RetrieveTileCapabilitiesAsync(cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(retrieveTileCapabilitiesTask.AsTask);
            this.tileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveCapabilitiesIfServiceErrorOccursAndLogItAsync()
        {
            // given
            var serviceException = new Exception(GetRandomString());

            var failedTileServiceException =
                new FailedTileServiceException(
                    message: "Failed tile service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedTileServiceException =
                new TileServiceException(
                    message: "Tile service error occurred, contact support.",
                    innerException: failedTileServiceException);

            this.tileBrokerMock.Setup(broker =>
                broker.GetTileCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<TileCapabilities> retrieveTileCapabilitiesTask =
                this.tileService.RetrieveTileCapabilitiesAsync(
                    TestContext.Current.CancellationToken);

            TileServiceException actualTileServiceException =
                await Assert.ThrowsAsync<TileServiceException>(
                    retrieveTileCapabilitiesTask.AsTask);

            // then
            actualTileServiceException.Should().BeEquivalentTo(
                expectedTileServiceException);

            this.tileBrokerMock.Verify(broker =>
                broker.GetTileCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTileServiceException))),
                        Times.Once);

            this.tileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
