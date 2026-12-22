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
using TerraMap.Providers.OpenStreetMap.Models.Brokers.OpenStreetMaps;

namespace TerraMap.Providers.OpenStreetMap.Tests.Unit.Services.Foundations.OpenStreetMapTiles
{
    public partial class OpenStreetMapTileServiceTests
    {
        [Theory]
        [InlineData(false, 600, null, null, 600)]
        [InlineData(false, 600, 100, 9000, 500)]
        [InlineData(false, null, null, 9000, 9000)]
        [InlineData(false, null, null, null, 604800)]
        [InlineData(true, 600, null, 9000, 0)]
        public async Task ShouldRetrieveTileAsync(
            bool isCachingForbidden,
            int? maximumAgeInSeconds,
            int? ageInSeconds,
            int? expiresInSeconds,
            int expectedLifetimeInSeconds)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            DateTimeOffset currentDate = GetRandomDateTimeOffset();
            TileCoordinate inputTileCoordinate = CreateRandomTileCoordinate();

            var openStreetMapTile = new OpenStreetMapTile
            {
                Content = [1, 2, 3],
                ContentType = GetRandomString(),
                EntityTag = GetRandomString(),
                IsCachingForbidden = isCachingForbidden,
                MaximumAge = maximumAgeInSeconds is int age ? TimeSpan.FromSeconds(age) : null,
                Age = ageInSeconds is int spent ? TimeSpan.FromSeconds(spent) : null,
                ExpiresDate = expiresInSeconds is int expires ? currentDate.AddSeconds(expires) : null
            };

            var expectedTile = new Tile
            {
                Coordinate = inputTileCoordinate,
                Content = [1, 2, 3],
                ContentType = openStreetMapTile.ContentType,
                EntityTag = openStreetMapTile.EntityTag,
                ExpiresDate = currentDate.AddSeconds(expectedLifetimeInSeconds)
            };

            this.openStreetMapBrokerMock.Setup(broker =>
                broker.GetTileAsync(
                    inputTileCoordinate.Zoom,
                    inputTileCoordinate.X,
                    inputTileCoordinate.Y,
                    cancellationToken))
                        .ReturnsAsync(openStreetMapTile);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(currentDate);

            // when
            Tile actualTile =
                await this.openStreetMapTileService.RetrieveTileAsync(inputTileCoordinate, cancellationToken);

            // then
            actualTile.Should().BeEquivalentTo(expectedTile);
            VerifyBrokerCall(inputTileCoordinate);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveNoTileIfServerHasNoTileAsync()
        {
            // given
            TileCoordinate someTileCoordinate = CreateRandomTileCoordinate();

            var httpRequestException = new HttpRequestException(
                message: GetRandomString(),
                inner: null,
                statusCode: HttpStatusCode.NotFound);

            SetupBrokerFailure(someTileCoordinate, httpRequestException);

            // when
            Tile actualTile =
                await this.openStreetMapTileService.RetrieveTileAsync(
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            // then
            actualTile.Should().BeNull();
            VerifyBrokerCall(someTileCoordinate);
            VerifyNoOtherCalls();
        }
    }
}
