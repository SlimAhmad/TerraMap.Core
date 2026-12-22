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

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();

            var expectedTileOrchestrationDependencyException =
                new TileOrchestrationDependencyException(
                    message: "Tile orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.tileMemoryCacheServiceMock.Setup(service =>
                service.RetrieveTileByCoordinateAsync(someTileCoordinate, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.tileOrchestrationService.RetrieveTileAsync(
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            TileOrchestrationDependencyException actualTileOrchestrationDependencyException =
                await Assert.ThrowsAsync<TileOrchestrationDependencyException>(
                    retrieveTileTask.AsTask);

            // then
            actualTileOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedTileOrchestrationDependencyException);

            VerifyMemoryCacheRead(someTileCoordinate);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTileOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync()
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutTileOrchestrationException =
                new TimeoutTileOrchestrationException(
                    message: "Failed tile orchestration timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedTileOrchestrationDependencyException =
                new TileOrchestrationDependencyException(
                    message: "Tile orchestration dependency error occurred, contact support.",
                    innerException: timeoutTileOrchestrationException);

            this.tileMemoryCacheServiceMock.Setup(service =>
                service.RetrieveTileByCoordinateAsync(someTileCoordinate, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.tileOrchestrationService.RetrieveTileAsync(
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            TileOrchestrationDependencyException actualTileOrchestrationDependencyException =
                await Assert.ThrowsAsync<TileOrchestrationDependencyException>(
                    retrieveTileTask.AsTask);

            // then
            actualTileOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedTileOrchestrationDependencyException);

            VerifyMemoryCacheRead(someTileCoordinate);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTileOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.tileOrchestrationService.RetrieveTileAsync(someTileCoordinate, cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(retrieveTileTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();
            var serviceException = new Exception(GetRandomString());

            var failedTileOrchestrationServiceException =
                new FailedTileOrchestrationServiceException(
                    message: "Failed tile orchestration service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedTileOrchestrationServiceException =
                new TileOrchestrationServiceException(
                    message: "Tile orchestration service error occurred, contact support.",
                    innerException: failedTileOrchestrationServiceException);

            this.tileMemoryCacheServiceMock.Setup(service =>
                service.RetrieveTileByCoordinateAsync(someTileCoordinate, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.tileOrchestrationService.RetrieveTileAsync(
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            TileOrchestrationServiceException actualTileOrchestrationServiceException =
                await Assert.ThrowsAsync<TileOrchestrationServiceException>(
                    retrieveTileTask.AsTask);

            // then
            actualTileOrchestrationServiceException.Should().BeEquivalentTo(
                expectedTileOrchestrationServiceException);

            VerifyMemoryCacheRead(someTileCoordinate);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTileOrchestrationServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
