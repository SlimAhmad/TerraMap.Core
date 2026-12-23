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
using TerraMap.Abstractions.Tiles.Exceptions;
using TerraMap.Providers.OpenStreetMap.Models.Configurations;
using TerraMap.Providers.OpenStreetMap.Models.Services.Foundations.OpenStreetMapTiles.Exceptions;
using TerraMap.Providers.OpenStreetMap.Services.Foundations.OpenStreetMapTiles;
using Tynamix.ObjectFiller;
using Xeptions;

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

        [Fact]
        public void ShouldAllowOfflineDownloadIfServerAllowsIt()
        {
            // given
            var openStreetMapConfiguration = new OpenStreetMapConfiguration
            {
                UserAgent = "TerraMapTests/1.0",
                TileUrlTemplate = "https://tiles.example.com/{z}/{x}/{y}.png",
                IsOfflineDownloadAllowed = true
            };

            // when
            using var openStreetMapTileProvider =
                new OpenStreetMapTileProvider(openStreetMapConfiguration);

            // then
            openStreetMapTileProvider.Capabilities.IsOfflineDownloadAllowed.Should().BeTrue();
        }

        [Theory]
        [InlineData("https://tile.openstreetmap.org/{z}/{x}/{y}.png")]
        [InlineData("https://a.tile.OpenStreetMap.org/{z}/{x}/{y}.png")]
        public void ShouldThrowArgumentExceptionOnCreateIfPublicServerIsUsedForOfflineDownload(
            string publicTileUrlTemplate)
        {
            // given
            var openStreetMapConfiguration = new OpenStreetMapConfiguration
            {
                UserAgent = "TerraMapTests/1.0",
                TileUrlTemplate = publicTileUrlTemplate,
                IsOfflineDownloadAllowed = true
            };

            // when
            Action createAction = () => new OpenStreetMapTileProvider(openStreetMapConfiguration);

            // then
            createAction.Should().Throw<ArgumentException>();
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

        public static TheoryData<Xeption, Type> ServiceExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption, Type>
            {
                {
                    new OpenStreetMapTileValidationException(GetRandomString(), innerException),
                    typeof(ITileProviderValidationException)
                },
                {
                    new OpenStreetMapTileDependencyValidationException(GetRandomString(), innerException),
                    typeof(ITileProviderValidationException)
                },
                {
                    new OpenStreetMapTileDependencyException(GetRandomString(), innerException),
                    typeof(ITileProviderDependencyException)
                },
                {
                    new OpenStreetMapTileServiceException(GetRandomString(), innerException),
                    typeof(ITileProviderServiceException)
                }
            };
        }

        [Theory]
        [MemberData(nameof(ServiceExceptions))]
        public async Task ShouldThrowProviderExceptionOnGetIfServiceFailsAsync(
            Xeption serviceException,
            Type expectedExceptionType)
        {
            // given
            TileCoordinate someTileCoordinate = new Filler<TileCoordinate>().Create();

            this.openStreetMapTileServiceMock.Setup(service =>
                service.RetrieveTileAsync(someTileCoordinate, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Tile> getTileTask =
                this.openStreetMapTileProvider.GetTileAsync(
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            Exception actualException =
                await Assert.ThrowsAnyAsync<Exception>(getTileTask.AsTask);

            // then
            actualException.Should().BeAssignableTo(expectedExceptionType);
            actualException.InnerException.Should().BeSameAs(serviceException.InnerException);
            actualException.Data.Should().BeEquivalentTo(serviceException.InnerException.Data);
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}
