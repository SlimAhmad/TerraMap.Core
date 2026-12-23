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
using TerraMap.Providers.Nominatim.Models.Configurations;
using TerraMap.Providers.Nominatim.Services.Foundations.NominatimPlaces;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Nominatim.Tests.Unit
{
    public class NominatimPlaceProviderTests
    {
        private readonly Mock<INominatimPlaceService> nominatimPlaceServiceMock;
        private readonly NominatimPlaceProvider nominatimPlaceProvider;

        public NominatimPlaceProviderTests()
        {
            this.nominatimPlaceServiceMock = new Mock<INominatimPlaceService>();
            this.nominatimPlaceProvider = new NominatimPlaceProvider(this.nominatimPlaceServiceMock.Object);
        }

        [Fact]
        public async Task ShouldGetPlacesAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            PlaceRequest inputPlaceRequest = new Filler<PlaceRequest>().Create();
            List<Place> returnedValue = new Filler<Place>().Create(count: 3).ToList();
            List<Place> expectedValue = returnedValue.DeepClone();

            this.nominatimPlaceServiceMock.Setup(service =>
                service.RetrievePlacesAsync(inputPlaceRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            List<Place> actualValue =
                await this.nominatimPlaceProvider.GetPlacesAsync(inputPlaceRequest, cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.nominatimPlaceServiceMock.Verify(service =>
                service.RetrievePlacesAsync(inputPlaceRequest, cancellationToken),
                    Times.Once);

            this.nominatimPlaceServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public void ShouldDescribeWhatNominatimSupports()
        {
            // given
            var nominatimConfiguration = new NominatimConfiguration
            {
                ServerUrl = "http://localhost:8080",
                UserAgent = "TerraMapTests/1.0"
            };

            var expectedPlaceCapabilities = new PlaceCapabilities
            {
                IsCenterSupported = true,
                IsBoundsSupported = true,
                MaximumResultCount = 40,
                Attribution = "© OpenStreetMap contributors"
            };

            // when
            using var nominatimPlaceProvider = new NominatimPlaceProvider(nominatimConfiguration);

            // then
            nominatimPlaceProvider.Name.Should().Be("Nominatim");
            nominatimPlaceProvider.Capabilities.Should().BeEquivalentTo(expectedPlaceCapabilities);
        }

        [Theory]
        [InlineData(null, "TerraMapTests/1.0")]
        [InlineData("http://localhost:8080", null)]
        public void ShouldThrowArgumentExceptionOnCreateIfSettingIsMissing(string serverUrl, string userAgent)
        {
            // given
            var nominatimConfiguration = new NominatimConfiguration
            {
                ServerUrl = serverUrl,
                UserAgent = userAgent
            };

            // when
            Action createAction = () => new NominatimPlaceProvider(nominatimConfiguration);

            // then
            createAction.Should().Throw<ArgumentException>();
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}
