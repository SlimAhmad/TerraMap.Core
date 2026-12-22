// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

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
        public async Task ShouldThrowValidationExceptionOnRetrieveIfValidationErrorOccursAsync(Xeption validationException)
        {
            // given
            TileCoordinate someTileCoordinate = new Filler<TileCoordinate>().Create();
            var innerException = validationException.InnerException as Xeption;

            var expectedTileClientValidationException =
                new TileClientValidationException(
                    message: "Tile client validation error occurred, fix the errors and try again.",
                    innerException: innerException,
                    data: innerException.Data);

            this.tileServiceMock.Setup(service =>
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

            this.tileServiceMock.Verify(service =>
                service.RetrieveTileAsync(someTileCoordinate, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.tileServiceMock.VerifyNoOtherCalls();
        }
    }
}
