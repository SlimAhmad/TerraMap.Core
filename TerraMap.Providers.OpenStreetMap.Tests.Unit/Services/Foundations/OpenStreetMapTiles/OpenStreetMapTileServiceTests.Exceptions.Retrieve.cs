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
    }
}
