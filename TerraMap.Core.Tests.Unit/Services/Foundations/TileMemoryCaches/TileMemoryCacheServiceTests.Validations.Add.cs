// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Foundations.TileMemoryCaches.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.TileMemoryCaches
{
    public partial class TileMemoryCacheServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfTileIsNullAndLogItAsync()
        {
            // given
            Tile nullTile = null;

            var nullTileMemoryCacheException =
                new NullTileMemoryCacheException(message: "Tile is null.");

            var expectedTileMemoryCacheValidationException =
                new TileMemoryCacheValidationException(
                    message: "Tile memory cache validation error occurred, fix the errors and try again.",
                    innerException: nullTileMemoryCacheException);

            // when
            ValueTask<Tile> addTileTask =
                this.tileMemoryCacheService.AddTileAsync(
                    nullTile,
                    TestContext.Current.CancellationToken);

            TileMemoryCacheValidationException actualTileMemoryCacheValidationException =
                await Assert.ThrowsAsync<TileMemoryCacheValidationException>(
                    addTileTask.AsTask);

            // then
            actualTileMemoryCacheValidationException.Should().BeEquivalentTo(
                expectedTileMemoryCacheValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedTileMemoryCacheValidationException))),
                        Times.Once);

            this.tileMemoryCacheBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
