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
using TerraMap.Providers.Mapbox.Models.Configurations;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTiles.Exceptions;
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxTiles;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit
{
    public class MapboxTileProviderTests
    {
        private readonly Mock<IMapboxTileService> mapboxTileServiceMock;
        private readonly MapboxTileProvider mapboxTileProvider;

        public MapboxTileProviderTests()
        {
            this.mapboxTileServiceMock = new Mock<IMapboxTileService>();

            this.mapboxTileProvider =
                new MapboxTileProvider(this.mapboxTileServiceMock.Object);
        }

        [Fact]
        public async Task ShouldGetTileAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            TileCoordinate inputTileCoordinate = new Filler<TileCoordinate>().Create();
            var returnedTile = new Tile { Coordinate = inputTileCoordinate, Content = [1, 2, 3] };
            Tile expectedTile = returnedTile.DeepClone();

            this.mapboxTileServiceMock.Setup(service =>
                service.RetrieveTileAsync(inputTileCoordinate, cancellationToken))
                    .ReturnsAsync(returnedTile);

            // when
            Tile actualTile =
                await this.mapboxTileProvider.GetTileAsync(inputTileCoordinate, cancellationToken);

            // then
            actualTile.Should().BeEquivalentTo(expectedTile);

            this.mapboxTileServiceMock.Verify(service =>
                service.RetrieveTileAsync(inputTileCoordinate, cancellationToken),
                    Times.Once);

            this.mapboxTileServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void ShouldDescribeWhatTheTermsAllow(bool isPersistentCachingAllowed)
        {
            // given
            MapboxConfiguration mapboxConfiguration = CreateConfiguration();
            mapboxConfiguration.IsPersistentCachingAllowed = isPersistentCachingAllowed;

            var expectedTileCapabilities = new TileCapabilities
            {
                MinimumZoom = 0,
                MaximumZoom = 22,
                TileSize = 512,
                IsPersistentCachingAllowed = isPersistentCachingAllowed,
                IsOfflineDownloadAllowed = false,
                Attribution = "© Mapbox © OpenStreetMap"
            };

            // when
            using var mapboxTileProvider = new MapboxTileProvider(mapboxConfiguration);

            // then
            mapboxTileProvider.Capabilities.Should().BeEquivalentTo(expectedTileCapabilities);
        }

        [Fact]
        public void ShouldNameTilesByStyleWithoutAccessToken()
        {
            // given
            MapboxConfiguration mapboxConfiguration = CreateConfiguration();
            mapboxConfiguration.StyleOwner = "fleet";
            mapboxConfiguration.StyleId = "night";
            mapboxConfiguration.IsHighDensity = true;

            // when
            using var mapboxTileProvider = new MapboxTileProvider(mapboxConfiguration);

            // then
            mapboxTileProvider.Name.Should().Be("Mapbox/fleet/night/512@2x");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("sk.secret")]
        public void ShouldThrowArgumentExceptionOnCreateIfAccessTokenIsInvalid(string invalidAccessToken)
        {
            // given
            MapboxConfiguration mapboxConfiguration = CreateConfiguration();
            mapboxConfiguration.AccessToken = invalidAccessToken;

            // when
            Action createAction = () => new MapboxTileProvider(mapboxConfiguration);

            // then
            createAction.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void ShouldThrowArgumentExceptionOnCreateIfTileSizeIsInvalid()
        {
            // given
            MapboxConfiguration mapboxConfiguration = CreateConfiguration();
            mapboxConfiguration.TileSize = 300;

            // when
            Action createAction = () => new MapboxTileProvider(mapboxConfiguration);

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
                    new MapboxTileValidationException(GetRandomString(), innerException),
                    typeof(ITileProviderValidationException)
                },
                {
                    new MapboxTileDependencyValidationException(GetRandomString(), innerException),
                    typeof(ITileProviderValidationException)
                },
                {
                    new MapboxTileDependencyException(GetRandomString(), innerException),
                    typeof(ITileProviderDependencyException)
                },
                {
                    new MapboxTileServiceException(GetRandomString(), innerException),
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

            this.mapboxTileServiceMock.Setup(service =>
                service.RetrieveTileAsync(someTileCoordinate, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Tile> getTileTask =
                this.mapboxTileProvider.GetTileAsync(
                    someTileCoordinate,
                    TestContext.Current.CancellationToken);

            Exception actualException =
                await Assert.ThrowsAnyAsync<Exception>(getTileTask.AsTask);

            // then
            actualException.Should().BeAssignableTo(expectedExceptionType);
            actualException.InnerException.Should().BeSameAs(serviceException.InnerException);
            actualException.Data.Should().BeEquivalentTo(serviceException.InnerException.Data);
        }

        private static MapboxConfiguration CreateConfiguration()
        {
            var mapboxConfiguration = new MapboxConfiguration();
            mapboxConfiguration.AccessToken = "pk.test";

            return mapboxConfiguration;
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}
