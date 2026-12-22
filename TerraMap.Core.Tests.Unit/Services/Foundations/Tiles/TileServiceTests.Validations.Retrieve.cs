// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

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
        public async Task ShouldThrowValidationExceptionOnRetrieveIfTileCoordinateIsNullAndLogItAsync()
        {
            // given
            TileCoordinate nullTileCoordinate = null;

            var nullTileCoordinateException =
                new NullTileCoordinateException(message: "Tile coordinate is null.");

            var expectedTileValidationException =
                new TileValidationException(
                    message: "Tile validation error occurred, fix the errors and try again.",
                    innerException: nullTileCoordinateException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.tileService.RetrieveTileAsync(
                    nullTileCoordinate,
                    TestContext.Current.CancellationToken);

            TileValidationException actualTileValidationException =
                await Assert.ThrowsAsync<TileValidationException>(
                    retrieveTileTask.AsTask);

            // then
            actualTileValidationException.Should().BeEquivalentTo(
                expectedTileValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTileValidationException))),
                        Times.Once);

            this.tileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(31)]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfZoomIsInvalidAndLogItAsync(int invalidZoom)
        {
            // given
            var invalidTileCoordinate = new TileCoordinate { Zoom = invalidZoom, X = 0, Y = 0 };

            var invalidTileCoordinateException =
                new InvalidTileCoordinateException(
                    message: "Tile coordinate is invalid, fix the errors and try again.");

            invalidTileCoordinateException.UpsertDataList(
                key: nameof(TileCoordinate.Zoom),
                value: "Value must be between 0 and 30");

            var expectedTileValidationException =
                new TileValidationException(
                    message: "Tile validation error occurred, fix the errors and try again.",
                    innerException: invalidTileCoordinateException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.tileService.RetrieveTileAsync(
                    invalidTileCoordinate,
                    TestContext.Current.CancellationToken);

            TileValidationException actualTileValidationException =
                await Assert.ThrowsAsync<TileValidationException>(
                    retrieveTileTask.AsTask);

            // then
            actualTileValidationException.Should().BeEquivalentTo(
                expectedTileValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTileValidationException))),
                        Times.Once);

            this.tileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(0, 1, 0)]
        [InlineData(3, 8, 7)]
        [InlineData(3, -1, 7)]
        [InlineData(30, 1073741824, 1073741823)]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfTileIsOutsideMatrixAndLogItAsync(
            int zoom,
            long invalidIndex,
            long maximumIndex)
        {
            // given
            var invalidTileCoordinate = new TileCoordinate { Zoom = zoom, X = invalidIndex, Y = invalidIndex };

            var invalidTileCoordinateException =
                new InvalidTileCoordinateException(
                    message: "Tile coordinate is invalid, fix the errors and try again.");

            invalidTileCoordinateException.UpsertDataList(
                key: nameof(TileCoordinate.X),
                value: $"Value must be between 0 and {maximumIndex}");

            invalidTileCoordinateException.UpsertDataList(
                key: nameof(TileCoordinate.Y),
                value: $"Value must be between 0 and {maximumIndex}");

            var expectedTileValidationException =
                new TileValidationException(
                    message: "Tile validation error occurred, fix the errors and try again.",
                    innerException: invalidTileCoordinateException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.tileService.RetrieveTileAsync(
                    invalidTileCoordinate,
                    TestContext.Current.CancellationToken);

            TileValidationException actualTileValidationException =
                await Assert.ThrowsAsync<TileValidationException>(
                    retrieveTileTask.AsTask);

            // then
            actualTileValidationException.Should().BeEquivalentTo(
                expectedTileValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTileValidationException))),
                        Times.Once);

            this.tileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(4)]
        [InlineData(11)]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfZoomIsNotSupportedAndLogItAsync(int unsupportedZoom)
        {
            // given
            var unsupportedTileCoordinate = new TileCoordinate { Zoom = unsupportedZoom, X = 0, Y = 0 };
            var tileCapabilities = new TileCapabilities { MinimumZoom = 5, MaximumZoom = 10 };

            var notSupportedTileException =
                new NotSupportedTileException(
                    message: $"Tile zoom {unsupportedZoom} is not supported, " +
                        "the provider supports zoom 5 to 10.");

            var expectedTileValidationException =
                new TileValidationException(
                    message: "Tile validation error occurred, fix the errors and try again.",
                    innerException: notSupportedTileException);

            this.tileBrokerMock.Setup(broker =>
                broker.GetTileCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(tileCapabilities);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.tileService.RetrieveTileAsync(
                    unsupportedTileCoordinate,
                    TestContext.Current.CancellationToken);

            TileValidationException actualTileValidationException =
                await Assert.ThrowsAsync<TileValidationException>(
                    retrieveTileTask.AsTask);

            // then
            actualTileValidationException.Should().BeEquivalentTo(
                expectedTileValidationException);

            this.tileBrokerMock.Verify(broker =>
                broker.GetTileCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTileValidationException))),
                        Times.Once);

            this.tileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfTileIsNotFoundAndLogItAsync()
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();
            Tile noTile = null;

            var notFoundTileException =
                new NotFoundTileException(
                    message: $"Could not find tile at zoom {someTileCoordinate.Zoom}, " +
                        $"x {someTileCoordinate.X} and y {someTileCoordinate.Y}.");

            var expectedTileValidationException =
                new TileValidationException(
                    message: "Tile validation error occurred, fix the errors and try again.",
                    innerException: notFoundTileException);

            this.tileBrokerMock.Setup(broker =>
                broker.GetTileCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(CreateTileCapabilities());

            this.tileBrokerMock.Setup(broker =>
                broker.GetTileAsync(someTileCoordinate, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(noTile);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.tileService.RetrieveTileAsync(
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            TileValidationException actualTileValidationException =
                await Assert.ThrowsAsync<TileValidationException>(
                    retrieveTileTask.AsTask);

            // then
            actualTileValidationException.Should().BeEquivalentTo(
                expectedTileValidationException);

            this.tileBrokerMock.Verify(broker =>
                broker.GetTileCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.tileBrokerMock.Verify(broker =>
                broker.GetTileAsync(someTileCoordinate, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTileValidationException))),
                        Times.Once);

            this.tileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfTileProviderIsNotRegisteredAndLogItAsync()
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();
            TileCapabilities noTileCapabilities = null;

            var notSupportedTileException =
                new NotSupportedTileException(
                    message: "Tiles are not supported, no tile provider is registered.");

            var expectedTileValidationException =
                new TileValidationException(
                    message: "Tile validation error occurred, fix the errors and try again.",
                    innerException: notSupportedTileException);

            this.tileBrokerMock.Setup(broker =>
                broker.GetTileCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(noTileCapabilities);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.tileService.RetrieveTileAsync(
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            TileValidationException actualTileValidationException =
                await Assert.ThrowsAsync<TileValidationException>(
                    retrieveTileTask.AsTask);

            // then
            actualTileValidationException.Should().BeEquivalentTo(
                expectedTileValidationException);

            this.tileBrokerMock.Verify(broker =>
                broker.GetTileCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTileValidationException))),
                        Times.Once);

            this.tileBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
