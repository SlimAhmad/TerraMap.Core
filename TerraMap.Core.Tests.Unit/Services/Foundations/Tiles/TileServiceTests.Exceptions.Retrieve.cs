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
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfProviderRejectsAndLogItAsync()
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();
            var providerException = new FakeTileProviderValidationException(GetRandomString());

            var rejectedTileException =
                new RejectedTileException(
                    message: "Tile request was rejected by the provider, fix the errors and try again.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedTileDependencyValidationException =
                new TileDependencyValidationException(
                    message: "Tile dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedTileException);

            this.tileBrokerMock.Setup(broker =>
                broker.GetTileCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(CreateTileCapabilities());

            this.tileBrokerMock.Setup(broker =>
                broker.GetTileAsync(someTileCoordinate, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.tileService.RetrieveTileAsync(
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            TileDependencyValidationException actualTileDependencyValidationException =
                await Assert.ThrowsAsync<TileDependencyValidationException>(
                    retrieveTileTask.AsTask);

            // then
            actualTileDependencyValidationException.Should().BeEquivalentTo(
                expectedTileDependencyValidationException);

            this.tileBrokerMock.Verify(broker =>
                broker.GetTileCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.tileBrokerMock.Verify(broker =>
                broker.GetTileAsync(someTileCoordinate, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTileDependencyValidationException))),
                        Times.Once);

            this.tileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ProviderFailures))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfProviderFailsAndLogItAsync(
            Exception providerException)
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();

            var failedTileDependencyException =
                new FailedTileDependencyException(
                    message: "Failed tile dependency error occurred, contact support.",
                    innerException: providerException,
                    data: providerException.Data);

            var expectedTileDependencyException =
                new TileDependencyException(
                    message: "Tile dependency error occurred, contact support.",
                    innerException: failedTileDependencyException);

            this.tileBrokerMock.Setup(broker =>
                broker.GetTileCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(CreateTileCapabilities());

            this.tileBrokerMock.Setup(broker =>
                broker.GetTileAsync(someTileCoordinate, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(providerException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.tileService.RetrieveTileAsync(
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            TileDependencyException actualTileDependencyException =
                await Assert.ThrowsAsync<TileDependencyException>(
                    retrieveTileTask.AsTask);

            // then
            actualTileDependencyException.Should().BeEquivalentTo(
                expectedTileDependencyException);

            this.tileBrokerMock.Verify(broker =>
                broker.GetTileCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.tileBrokerMock.Verify(broker =>
                broker.GetTileAsync(someTileCoordinate, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTileDependencyException))),
                        Times.Once);

            this.tileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync(
            bool isInnerTokenCancelled)
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();

            // HttpClient reports its own timeout with an inner token that is already cancelled.
            var operationCanceledException =
                new OperationCanceledException(new CancellationToken(canceled: isInnerTokenCancelled));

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
                    .ReturnsAsync(CreateTileCapabilities());

            this.tileBrokerMock.Setup(broker =>
                broker.GetTileAsync(someTileCoordinate, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.tileService.RetrieveTileAsync(
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            TileDependencyException actualTileDependencyException =
                await Assert.ThrowsAsync<TileDependencyException>(
                    retrieveTileTask.AsTask);

            // then
            actualTileDependencyException.Should().BeEquivalentTo(
                expectedTileDependencyException);

            this.tileBrokerMock.Verify(broker =>
                broker.GetTileCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.tileBrokerMock.Verify(broker =>
                broker.GetTileAsync(someTileCoordinate, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTileDependencyException))),
                        Times.Once);

            this.tileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.tileService.RetrieveTileAsync(someTileCoordinate, cancelledToken);

            // then
            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveTileTask.AsTask);

            actualException.CancellationToken.Should().Be(cancelledToken);
            this.tileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();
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
                    .ReturnsAsync(CreateTileCapabilities());

            this.tileBrokerMock.Setup(broker =>
                broker.GetTileAsync(someTileCoordinate, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.tileService.RetrieveTileAsync(
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            TileServiceException actualTileServiceException =
                await Assert.ThrowsAsync<TileServiceException>(
                    retrieveTileTask.AsTask);

            // then
            actualTileServiceException.Should().BeEquivalentTo(
                expectedTileServiceException);

            this.tileBrokerMock.Verify(broker =>
                broker.GetTileCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.tileBrokerMock.Verify(broker =>
                broker.GetTileAsync(someTileCoordinate, It.IsAny<CancellationToken>()),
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
