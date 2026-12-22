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
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxTiles
{
    public partial class MapboxTileServiceTests
    {
        [Theory]
        [InlineData(false, 600, null, null, 600)]
        [InlineData(false, 600, 100, 9000, 500)]
        [InlineData(false, null, null, 9000, 9000)]
        [InlineData(false, null, null, null, null)]
        [InlineData(false, 7776000, null, null, 2592000)]
        [InlineData(false, null, null, 7776000, 2592000)]
        [InlineData(true, 600, null, 9000, 0)]
        public async Task ShouldRetrieveTileAsync(
            bool isCachingForbidden,
            int? maximumAgeInSeconds,
            int? ageInSeconds,
            int? expiresInSeconds,
            int? expectedLifetimeInSeconds)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            DateTimeOffset currentDate = GetRandomDateTimeOffset();
            TileCoordinate inputTileCoordinate = CreateRandomTileCoordinate();

            var mapboxTile = new MapboxTile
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
                ContentType = mapboxTile.ContentType,
                EntityTag = mapboxTile.EntityTag,
                ExpiresDate = expectedLifetimeInSeconds is int lifetime ? currentDate.AddSeconds(lifetime) : null
            };

            this.mapboxBrokerMock.Setup(broker =>
                broker.GetTileAsync(
                    inputTileCoordinate.Zoom,
                    inputTileCoordinate.X,
                    inputTileCoordinate.Y,
                    cancellationToken))
                        .ReturnsAsync(mapboxTile);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(currentDate);

            // when
            Tile actualTile =
                await this.mapboxTileService.RetrieveTileAsync(inputTileCoordinate, cancellationToken);

            // then
            actualTile.Should().BeEquivalentTo(expectedTile);
            VerifyBrokerCall(inputTileCoordinate);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
