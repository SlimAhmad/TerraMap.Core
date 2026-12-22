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
using TerraMap.Core.Models.Clients.Tiles.Exceptions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.Tiles
{
    public partial class TileClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfValidationErrorOccursAsync(
            Xeption validationException)
        {
            // given
            TileCoordinate someTileCoordinate = new Filler<TileCoordinate>().Create();
            var innerException = validationException.InnerException as Xeption;

            var expectedTileClientValidationException =
                new TileClientValidationException(
                    message: "Tile client validation error occurred, fix the errors and try again.",
                    innerException: innerException,
                    data: innerException.Data);

            this.tileOrchestrationServiceMock.Setup(service =>
                service.RetrieveTileAsync(someTileCoordinate, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.tileClient.RetrieveTileAsync(
                    someTileCoordinate, TestContext.Current.CancellationToken);

            TileClientValidationException actualTileClientValidationException =
                await Assert.ThrowsAsync<TileClientValidationException>(
                    retrieveTileTask.AsTask);

            // then
            actualTileClientValidationException.Should().BeEquivalentTo(
                expectedTileClientValidationException);

            this.tileOrchestrationServiceMock.Verify(service =>
                service.RetrieveTileAsync(someTileCoordinate, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.tileOrchestrationServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfDependencyErrorOccursAsync(
            Xeption dependencyException)
        {
            // given
            TileCoordinate someTileCoordinate = new Filler<TileCoordinate>().Create();
            var innerException = dependencyException.InnerException as Xeption;

            var expectedTileClientDependencyException =
                new TileClientDependencyException(
                    message: "Tile client dependency error occurred, contact support.",
                    innerException: innerException,
                    data: innerException.Data);

            this.tileOrchestrationServiceMock.Setup(service =>
                service.RetrieveTileAsync(someTileCoordinate, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.tileClient.RetrieveTileAsync(
                    someTileCoordinate, TestContext.Current.CancellationToken);

            TileClientDependencyException actualTileClientDependencyException =
                await Assert.ThrowsAsync<TileClientDependencyException>(
                    retrieveTileTask.AsTask);

            // then
            actualTileClientDependencyException.Should().BeEquivalentTo(
                expectedTileClientDependencyException);

            this.tileOrchestrationServiceMock.Verify(service =>
                service.RetrieveTileAsync(someTileCoordinate, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.tileOrchestrationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAsync()
        {
            // given
            TileCoordinate someTileCoordinate = new Filler<TileCoordinate>().Create();
            var serviceException = new Exception(GetRandomString());
            var innerException = new Xeption(serviceException.Message, serviceException);

            var expectedTileClientServiceException =
                new TileClientServiceException(
                    message: "Tile client service error occurred, contact support.",
                    innerException: innerException,
                    data: serviceException.Data);

            this.tileOrchestrationServiceMock.Setup(service =>
                service.RetrieveTileAsync(someTileCoordinate, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.tileClient.RetrieveTileAsync(
                    someTileCoordinate, TestContext.Current.CancellationToken);

            TileClientServiceException actualTileClientServiceException =
                await Assert.ThrowsAsync<TileClientServiceException>(
                    retrieveTileTask.AsTask);

            // then
            actualTileClientServiceException.Should().BeEquivalentTo(
                expectedTileClientServiceException);

            this.tileOrchestrationServiceMock.Verify(service =>
                service.RetrieveTileAsync(someTileCoordinate, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.tileOrchestrationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            TileCoordinate someTileCoordinate = new Filler<TileCoordinate>().Create();
            var cancelledToken = new CancellationToken(canceled: true);
            var operationCanceledException = new OperationCanceledException(cancelledToken);

            this.tileOrchestrationServiceMock.Setup(service =>
                service.RetrieveTileAsync(someTileCoordinate, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.tileClient.RetrieveTileAsync(someTileCoordinate, cancelledToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveTileTask.AsTask);

            // then
            actualException.Should().BeSameAs(operationCanceledException);

            this.tileOrchestrationServiceMock.Verify(service =>
                service.RetrieveTileAsync(someTileCoordinate, cancelledToken),
                    Times.Once);

            this.tileOrchestrationServiceMock.VerifyNoOtherCalls();
        }
    }
}
