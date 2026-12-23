// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Places;
using TerraMap.Providers.Mapbox.Models.Configurations;
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxPlaces;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit
{
    public class MapboxPlaceProviderTests
    {
        private readonly Mock<IMapboxPlaceService> mapboxPlaceServiceMock;
        private readonly MapboxPlaceProvider mapboxPlaceProvider;

        public MapboxPlaceProviderTests()
        {
            this.mapboxPlaceServiceMock = new Mock<IMapboxPlaceService>();
            this.mapboxPlaceProvider = new MapboxPlaceProvider(this.mapboxPlaceServiceMock.Object);
        }

        [Fact]
        public async Task ShouldGetPlacesAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            PlaceRequest inputPlaceRequest = new Filler<PlaceRequest>().Create();
            List<Place> returnedValue = new Filler<Place>().Create(count: 3).ToList();
            List<Place> expectedValue = returnedValue.DeepClone();

            this.mapboxPlaceServiceMock.Setup(service =>
                service.RetrievePlacesAsync(inputPlaceRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            List<Place> actualValue =
                await this.mapboxPlaceProvider.GetPlacesAsync(inputPlaceRequest, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.mapboxPlaceServiceMock.Verify(service =>
                service.RetrievePlacesAsync(inputPlaceRequest, cancellationToken),
                    Times.Once);

            this.mapboxPlaceServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public void ShouldDescribeWhatMapboxSupports()
        {
            // given
            var mapboxConfiguration = new MapboxConfiguration();
            mapboxConfiguration.AccessToken = "pk.test";

            var expectedPlaceCapabilities = new PlaceCapabilities
            {
                IsCenterSupported = true,
                IsBoundsSupported = true,
                MaximumResultCount = 10,
                Attribution = "© Mapbox © OpenStreetMap"
            };

            // when
            using var mapboxPlaceProvider = new MapboxPlaceProvider(mapboxConfiguration);

            // then
            mapboxPlaceProvider.Name.Should().Be("Mapbox");
            mapboxPlaceProvider.Capabilities.Should().BeEquivalentTo(expectedPlaceCapabilities);
        }

        [Theory]
        [InlineData(null)]
        [InlineData(" ")]
        [InlineData("sk.secret")]
        public void ShouldThrowArgumentExceptionOnCreateIfAccessTokenIsInvalid(string invalidAccessToken)
        {
            // given
            var mapboxConfiguration = new MapboxConfiguration();
            mapboxConfiguration.AccessToken = invalidAccessToken;

            // when
            Action createAction = () => new MapboxPlaceProvider(mapboxConfiguration);

            // then
            createAction.Should().Throw<ArgumentException>();
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}
