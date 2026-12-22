// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Orchestrations.Tiles.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Orchestrations.Tiles
{
    public partial class TileOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfTileCoordinateIsNullAndLogItAsync()
        {
            // given
            TileCoordinate nullTileCoordinate = null;

            var nullTileOrchestrationException =
                new NullTileOrchestrationException(message: "Tile coordinate is null.");

            var expectedTileOrchestrationValidationException =
                new TileOrchestrationValidationException(
                    message: "Tile orchestration validation error occurred, fix the errors and try again.",
                    innerException: nullTileOrchestrationException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.tileOrchestrationService.RetrieveTileAsync(
                    nullTileCoordinate,
                    TestContext.Current.CancellationToken);

            TileOrchestrationValidationException actualTileOrchestrationValidationException =
                await Assert.ThrowsAsync<TileOrchestrationValidationException>(
                    retrieveTileTask.AsTask);

            // then
            actualTileOrchestrationValidationException.Should().BeEquivalentTo(
                expectedTileOrchestrationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTileOrchestrationValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
