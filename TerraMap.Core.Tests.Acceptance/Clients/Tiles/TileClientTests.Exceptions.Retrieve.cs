// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Clients.Tiles.Exceptions;
using TerraMap.Core.Models.Services.Foundations.Tiles.Exceptions;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace TerraMap.Core.Tests.Acceptance.Clients.Tiles
{
    public partial class TileClientTests
    {
        [Theory]
        [InlineData(400, typeof(RejectedTileException))]
        [InlineData(404, typeof(NotFoundTileException))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfServerRejectsTileAsync(
            int statusCode,
            Type expectedInnerExceptionType)
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();
            SetupTileResponse(someTileCoordinate, Response.Create().WithStatusCode(statusCode));

            // when
            ValueTask<Tile> retrieveTileTask = this.clientBroker.RetrieveTileAsync(
                someTileCoordinate,
                TestContext.Current.CancellationToken);

            TileClientValidationException actualException =
                await Assert.ThrowsAsync<TileClientValidationException>(retrieveTileTask.AsTask);

            // then
            actualException.InnerException.Should().BeOfType(expectedInnerExceptionType);
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfZoomIsNotSupportedAsync()
        {
            // given
            var unsupportedTileCoordinate = new TileCoordinate { Zoom = 20, X = 0, Y = 0 };

            // when
            ValueTask<Tile> retrieveTileTask = this.clientBroker.RetrieveTileAsync(
                unsupportedTileCoordinate,
                TestContext.Current.CancellationToken);

            TileClientValidationException actualException =
                await Assert.ThrowsAsync<TileClientValidationException>(retrieveTileTask.AsTask);

            // then
            actualException.InnerException.Should().BeOfType<NotSupportedTileException>();
            this.wireMockServer.LogEntries.Should().BeEmpty();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfServerFailsAsync()
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();
            SetupTileResponse(someTileCoordinate, Response.Create().WithStatusCode(500));

            // when
            ValueTask<Tile> retrieveTileTask = this.clientBroker.RetrieveTileAsync(
                someTileCoordinate,
                TestContext.Current.CancellationToken);

            TileClientDependencyException actualException =
                await Assert.ThrowsAsync<TileClientDependencyException>(retrieveTileTask.AsTask);

            // then
            actualException.InnerException.Should().BeOfType<FailedTileDependencyException>();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfServerIsTooSlowAsync()
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();

            SetupTileResponse(
                someTileCoordinate,
                Response.Create().WithDelay(TimeSpan.FromSeconds(8)));

            // when
            ValueTask<Tile> retrieveTileTask = this.clientBroker.RetrieveTileAsync(
                someTileCoordinate,
                TestContext.Current.CancellationToken);

            TileClientDependencyException actualException =
                await Assert.ThrowsAsync<TileClientDependencyException>(retrieveTileTask.AsTask);

            // then
            actualException.InnerException.Should().BeOfType<TimeoutTileException>();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveIfCallerCancelsAsync()
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();

            SetupTileResponse(
                someTileCoordinate,
                Response.Create().WithDelay(TimeSpan.FromSeconds(8)));

            using var cancellationTokenSource =
                new CancellationTokenSource(TimeSpan.FromMilliseconds(100));

            // when
            ValueTask<Tile> retrieveTileTask = this.clientBroker.RetrieveTileAsync(
                someTileCoordinate,
                cancellationTokenSource.Token);

            // then
            await Assert.ThrowsAnyAsync<OperationCanceledException>(retrieveTileTask.AsTask);
        }

        private void SetupTileResponse(TileCoordinate tileCoordinate, IResponseBuilder response)
        {
            this.wireMockServer
                .Given(Request.Create().WithPath(GetTilePath(tileCoordinate)).UsingGet())
                .RespondWith(response);
        }
    }
}
