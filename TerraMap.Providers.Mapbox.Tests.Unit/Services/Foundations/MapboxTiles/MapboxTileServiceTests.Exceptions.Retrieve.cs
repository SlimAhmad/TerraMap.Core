// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Net;
using System.Net.Http;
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
    }
}
