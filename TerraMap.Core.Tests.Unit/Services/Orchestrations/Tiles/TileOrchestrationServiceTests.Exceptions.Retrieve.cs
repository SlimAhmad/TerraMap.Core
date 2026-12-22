// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Orchestrations.Tiles.Exceptions;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Orchestrations.Tiles
{
    public partial class TileOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();

            var expectedTileOrchestrationDependencyValidationException =
                new TileOrchestrationDependencyValidationException(
                    message: "Tile orchestration dependency validation error occurred, fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.tileMemoryCacheServiceMock.Setup(service =>
                service.RetrieveTileByCoordinateAsync(someTileCoordinate, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.tileOrchestrationService.RetrieveTileAsync(
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            TileOrchestrationDependencyValidationException actualTileOrchestrationDependencyValidationException =
                await Assert.ThrowsAsync<TileOrchestrationDependencyValidationException>(
                    retrieveTileTask.AsTask);

            // then
            actualTileOrchestrationDependencyValidationException.Should().BeEquivalentTo(
                expectedTileOrchestrationDependencyValidationException);

            VerifyMemoryCacheRead(someTileCoordinate);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTileOrchestrationDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
