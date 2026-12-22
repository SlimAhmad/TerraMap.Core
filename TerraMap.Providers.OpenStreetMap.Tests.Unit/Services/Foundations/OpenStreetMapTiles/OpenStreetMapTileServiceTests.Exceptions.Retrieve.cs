// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Providers.OpenStreetMap.Models.Services.Foundations.OpenStreetMapTiles.Exceptions;

namespace TerraMap.Providers.OpenStreetMap.Tests.Unit.Services.Foundations.OpenStreetMapTiles
{
    public partial class OpenStreetMapTileServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfBadRequestErrorOccursAndLogItAsync()
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();

            var httpRequestException = new HttpRequestException(
                message: GetRandomString(),
                inner: null,
                statusCode: HttpStatusCode.BadRequest);

            var rejectedOpenStreetMapTileException =
                new RejectedOpenStreetMapTileException(
                    message: "Tile request was rejected by the server, fix the errors and try again.",
                    innerException: httpRequestException,
                    data: httpRequestException.Data);

            var expectedOpenStreetMapTileDependencyValidationException =
                new OpenStreetMapTileDependencyValidationException(
                    message: "OpenStreetMap tile dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedOpenStreetMapTileException);

            SetupBrokerFailure(someTileCoordinate, httpRequestException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.openStreetMapTileService.RetrieveTileAsync(
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            OpenStreetMapTileDependencyValidationException actualOpenStreetMapTileDependencyValidationException =
                await Assert.ThrowsAsync<OpenStreetMapTileDependencyValidationException>(
                    retrieveTileTask.AsTask);

            // then
            actualOpenStreetMapTileDependencyValidationException.Should().BeEquivalentTo(
                expectedOpenStreetMapTileDependencyValidationException);

            VerifyBrokerCall(someTileCoordinate);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOpenStreetMapTileDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData(HttpStatusCode.Unauthorized)]
        [InlineData(HttpStatusCode.Forbidden)]
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrieveIfServerIsInaccessibleAndLogItAsync(
            HttpStatusCode? statusCode)
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();

            var httpRequestException = new HttpRequestException(
                message: GetRandomString(),
                inner: null,
                statusCode: statusCode);

            var failedOpenStreetMapTileDependencyException =
                new FailedOpenStreetMapTileDependencyException(
                    message: "Failed OpenStreetMap tile dependency error occurred, contact support.",
                    innerException: httpRequestException,
                    data: httpRequestException.Data);

            var expectedOpenStreetMapTileDependencyException =
                new OpenStreetMapTileDependencyException(
                    message: "OpenStreetMap tile dependency error occurred, contact support.",
                    innerException: failedOpenStreetMapTileDependencyException);

            SetupBrokerFailure(someTileCoordinate, httpRequestException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.openStreetMapTileService.RetrieveTileAsync(
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            OpenStreetMapTileDependencyException actualOpenStreetMapTileDependencyException =
                await Assert.ThrowsAsync<OpenStreetMapTileDependencyException>(
                    retrieveTileTask.AsTask);

            // then
            actualOpenStreetMapTileDependencyException.Should().BeEquivalentTo(
                expectedOpenStreetMapTileDependencyException);

            VerifyBrokerCall(someTileCoordinate);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedOpenStreetMapTileDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(HttpStatusCode.TooManyRequests)]
        [InlineData(HttpStatusCode.InternalServerError)]
        [InlineData(HttpStatusCode.ServiceUnavailable)]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfServerFailsAndLogItAsync(
            HttpStatusCode statusCode)
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();

            var httpRequestException = new HttpRequestException(
                message: GetRandomString(),
                inner: null,
                statusCode: statusCode);

            var failedOpenStreetMapTileDependencyException =
                new FailedOpenStreetMapTileDependencyException(
                    message: "Failed OpenStreetMap tile dependency error occurred, contact support.",
                    innerException: httpRequestException,
                    data: httpRequestException.Data);

            var expectedOpenStreetMapTileDependencyException =
                new OpenStreetMapTileDependencyException(
                    message: "OpenStreetMap tile dependency error occurred, contact support.",
                    innerException: failedOpenStreetMapTileDependencyException);

            SetupBrokerFailure(someTileCoordinate, httpRequestException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.openStreetMapTileService.RetrieveTileAsync(
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            OpenStreetMapTileDependencyException actualOpenStreetMapTileDependencyException =
                await Assert.ThrowsAsync<OpenStreetMapTileDependencyException>(
                    retrieveTileTask.AsTask);

            // then
            actualOpenStreetMapTileDependencyException.Should().BeEquivalentTo(
                expectedOpenStreetMapTileDependencyException);

            VerifyBrokerCall(someTileCoordinate);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOpenStreetMapTileDependencyException))),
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

            var timeoutOpenStreetMapTileException =
                new TimeoutOpenStreetMapTileException(
                    message: "Failed OpenStreetMap tile timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedOpenStreetMapTileDependencyException =
                new OpenStreetMapTileDependencyException(
                    message: "OpenStreetMap tile dependency error occurred, contact support.",
                    innerException: timeoutOpenStreetMapTileException);

            SetupBrokerFailure(someTileCoordinate, operationCanceledException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.openStreetMapTileService.RetrieveTileAsync(
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            OpenStreetMapTileDependencyException actualOpenStreetMapTileDependencyException =
                await Assert.ThrowsAsync<OpenStreetMapTileDependencyException>(
                    retrieveTileTask.AsTask);

            // then
            actualOpenStreetMapTileDependencyException.Should().BeEquivalentTo(
                expectedOpenStreetMapTileDependencyException);

            VerifyBrokerCall(someTileCoordinate);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOpenStreetMapTileDependencyException))),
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
                this.openStreetMapTileService.RetrieveTileAsync(someTileCoordinate, cancelledToken);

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

            var failedOpenStreetMapTileServiceException =
                new FailedOpenStreetMapTileServiceException(
                    message: "Failed OpenStreetMap tile service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedOpenStreetMapTileServiceException =
                new OpenStreetMapTileServiceException(
                    message: "OpenStreetMap tile service error occurred, contact support.",
                    innerException: failedOpenStreetMapTileServiceException);

            SetupBrokerFailure(someTileCoordinate, serviceException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.openStreetMapTileService.RetrieveTileAsync(
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            OpenStreetMapTileServiceException actualOpenStreetMapTileServiceException =
                await Assert.ThrowsAsync<OpenStreetMapTileServiceException>(
                    retrieveTileTask.AsTask);

            // then
            actualOpenStreetMapTileServiceException.Should().BeEquivalentTo(
                expectedOpenStreetMapTileServiceException);

            VerifyBrokerCall(someTileCoordinate);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedOpenStreetMapTileServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
