// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Tiles;
using TerraMap.Providers.OpenStreetMap.Models.Configurations;
using TerraMap.Providers.OpenStreetMap.Services.Foundations.OpenStreetMapTiles;
using Tynamix.ObjectFiller;

namespace TerraMap.Providers.OpenStreetMap.Tests.Unit
{
    public class OpenStreetMapTileProviderTests
    {
        private readonly Mock<IOpenStreetMapTileService> openStreetMapTileServiceMock;
        private readonly OpenStreetMapTileProvider openStreetMapTileProvider;

        public OpenStreetMapTileProviderTests()
        {
            this.openStreetMapTileServiceMock = new Mock<IOpenStreetMapTileService>();

            this.openStreetMapTileProvider =
                new OpenStreetMapTileProvider(this.openStreetMapTileServiceMock.Object);
        }

        [Fact]
        public async Task ShouldGetTileAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            TileCoordinate inputTileCoordinate = new Filler<TileCoordinate>().Create();
            var returnedTile = new Tile { Coordinate = inputTileCoordinate, Content = [1, 2, 3] };
            Tile expectedTile = returnedTile.DeepClone();

            this.openStreetMapTileServiceMock.Setup(service =>
                service.RetrieveTileAsync(inputTileCoordinate, cancellationToken))
                    .ReturnsAsync(returnedTile);

            // when
            Tile actualTile =
                await this.openStreetMapTileProvider.GetTileAsync(inputTileCoordinate, cancellationToken);

            // then
            actualTile.Should().BeEquivalentTo(expectedTile);

            this.openStreetMapTileServiceMock.Verify(service =>
                service.RetrieveTileAsync(inputTileCoordinate, cancellationToken),
                    Times.Once);

            this.openStreetMapTileServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public void ShouldDescribeWhatTheTilePolicyAllows()
        {
            // given
            var openStreetMapConfiguration = new OpenStreetMapConfiguration();
            openStreetMapConfiguration.UserAgent = "TerraMapTests/1.0";

            var expectedTileCapabilities = new TileCapabilities
            {
                MinimumZoom = 0,
                MaximumZoom = 19,
                TileSize = 256,
                IsPersistentCachingAllowed = true,
                IsOfflineDownloadAllowed = false,
                Attribution = "© OpenStreetMap contributors"
            };

            // when
            using var openStreetMapTileProvider =
                new OpenStreetMapTileProvider(openStreetMapConfiguration);

            // then
            openStreetMapTileProvider.Capabilities.Should().BeEquivalentTo(expectedTileCapabilities);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void ShouldThrowArgumentExceptionOnCreateIfUserAgentIsMissing(string missingUserAgent)
        {
            // given
            var openStreetMapConfiguration = new OpenStreetMapConfiguration();
            openStreetMapConfiguration.UserAgent = missingUserAgent;

            // when
            Action createAction = () => new OpenStreetMapTileProvider(openStreetMapConfiguration);

            // then
            createAction.Should().Throw<ArgumentException>();
        }
    }
}
