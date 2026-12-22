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
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfProviderFailsAndLogItAsync(Exception providerException)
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
    }
}
