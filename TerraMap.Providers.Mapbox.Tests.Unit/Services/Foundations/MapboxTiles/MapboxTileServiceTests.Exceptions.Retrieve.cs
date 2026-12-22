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
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTiles.Exceptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxTiles
{
    public partial class MapboxTileServiceTests
    {
        [Theory]
        [InlineData(HttpStatusCode.BadRequest)]
        [InlineData(HttpStatusCode.UnprocessableEntity)]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfRequestIsRejectedAndLogItAsync(
            HttpStatusCode statusCode)
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();

            var httpRequestException = new HttpRequestException(
                message: GetRandomString(),
                inner: null,
                statusCode: statusCode);

            var rejectedMapboxTileException =
                new RejectedMapboxTileException(
                    message: "Tile request was rejected by the server, fix the errors and try again.",
                    innerException: httpRequestException,
                    data: httpRequestException.Data);

            var expectedMapboxTileDependencyValidationException =
                new MapboxTileDependencyValidationException(
                    message: "Mapbox tile dependency validation error occurred, fix the errors and try again.",
                    innerException: rejectedMapboxTileException);

            SetupBrokerFailure(someTileCoordinate, httpRequestException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.mapboxTileService.RetrieveTileAsync(
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            MapboxTileDependencyValidationException actualMapboxTileDependencyValidationException =
                await Assert.ThrowsAsync<MapboxTileDependencyValidationException>(
                    retrieveTileTask.AsTask);

            // then
            actualMapboxTileDependencyValidationException.Should().BeEquivalentTo(
                expectedMapboxTileDependencyValidationException);

            VerifyBrokerCall(someTileCoordinate);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxTileDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData(HttpStatusCode.Unauthorized)]
        [InlineData(HttpStatusCode.Forbidden)]
        [InlineData(HttpStatusCode.NotFound)]
        [InlineData(HttpStatusCode.Gone)]
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrieveIfStyleIsInaccessibleAndLogItAsync(
            HttpStatusCode? statusCode)
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();

            var httpRequestException = new HttpRequestException(
                message: GetRandomString(),
                inner: null,
                statusCode: statusCode);

            var failedMapboxTileDependencyException =
                new FailedMapboxTileDependencyException(
                    message: "Failed Mapbox tile dependency error occurred, contact support.",
                    innerException: httpRequestException,
                    data: httpRequestException.Data);

            var expectedMapboxTileDependencyException =
                new MapboxTileDependencyException(
                    message: "Mapbox tile dependency error occurred, contact support.",
                    innerException: failedMapboxTileDependencyException);

            SetupBrokerFailure(someTileCoordinate, httpRequestException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.mapboxTileService.RetrieveTileAsync(
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            MapboxTileDependencyException actualMapboxTileDependencyException =
                await Assert.ThrowsAsync<MapboxTileDependencyException>(
                    retrieveTileTask.AsTask);

            // then
            actualMapboxTileDependencyException.Should().BeEquivalentTo(
                expectedMapboxTileDependencyException);

            VerifyBrokerCall(someTileCoordinate);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedMapboxTileDependencyException))),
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

            var failedMapboxTileDependencyException =
                new FailedMapboxTileDependencyException(
                    message: "Failed Mapbox tile dependency error occurred, contact support.",
                    innerException: httpRequestException,
                    data: httpRequestException.Data);

            var expectedMapboxTileDependencyException =
                new MapboxTileDependencyException(
                    message: "Mapbox tile dependency error occurred, contact support.",
                    innerException: failedMapboxTileDependencyException);

            SetupBrokerFailure(someTileCoordinate, httpRequestException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.mapboxTileService.RetrieveTileAsync(
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            MapboxTileDependencyException actualMapboxTileDependencyException =
                await Assert.ThrowsAsync<MapboxTileDependencyException>(
                    retrieveTileTask.AsTask);

            // then
            actualMapboxTileDependencyException.Should().BeEquivalentTo(
                expectedMapboxTileDependencyException);

            VerifyBrokerCall(someTileCoordinate);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxTileDependencyException))),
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

            var timeoutMapboxTileException =
                new TimeoutMapboxTileException(
                    message: "Failed Mapbox tile timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedMapboxTileDependencyException =
                new MapboxTileDependencyException(
                    message: "Mapbox tile dependency error occurred, contact support.",
                    innerException: timeoutMapboxTileException);

            SetupBrokerFailure(someTileCoordinate, operationCanceledException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.mapboxTileService.RetrieveTileAsync(
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            MapboxTileDependencyException actualMapboxTileDependencyException =
                await Assert.ThrowsAsync<MapboxTileDependencyException>(
                    retrieveTileTask.AsTask);

            // then
            actualMapboxTileDependencyException.Should().BeEquivalentTo(
                expectedMapboxTileDependencyException);

            VerifyBrokerCall(someTileCoordinate);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxTileDependencyException))),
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
                this.mapboxTileService.RetrieveTileAsync(someTileCoordinate, cancelledToken);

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

            var failedMapboxTileServiceException =
                new FailedMapboxTileServiceException(
                    message: "Failed Mapbox tile service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedMapboxTileServiceException =
                new MapboxTileServiceException(
                    message: "Mapbox tile service error occurred, contact support.",
                    innerException: failedMapboxTileServiceException);

            SetupBrokerFailure(someTileCoordinate, serviceException);

            // when
            ValueTask<Tile> retrieveTileTask =
                this.mapboxTileService.RetrieveTileAsync(
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            MapboxTileServiceException actualMapboxTileServiceException =
                await Assert.ThrowsAsync<MapboxTileServiceException>(
                    retrieveTileTask.AsTask);

            // then
            actualMapboxTileServiceException.Should().BeEquivalentTo(
                expectedMapboxTileServiceException);

            VerifyBrokerCall(someTileCoordinate);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapboxTileServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
