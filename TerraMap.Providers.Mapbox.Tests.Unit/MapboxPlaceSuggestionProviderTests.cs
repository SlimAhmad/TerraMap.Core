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
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Abstractions.PlaceSuggestions.Exceptions;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Configurations;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxPlaceSuggestions.Exceptions;
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxPlaceSuggestions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit
{
    public class MapboxPlaceSuggestionProviderTests
    {
        private readonly Mock<IMapboxPlaceSuggestionService> mapboxPlaceSuggestionServiceMock;
        private readonly MapboxPlaceSuggestionProvider mapboxPlaceSuggestionProvider;

        public MapboxPlaceSuggestionProviderTests()
        {
            this.mapboxPlaceSuggestionServiceMock = new Mock<IMapboxPlaceSuggestionService>();

            this.mapboxPlaceSuggestionProvider =
                new MapboxPlaceSuggestionProvider(this.mapboxPlaceSuggestionServiceMock.Object);
        }

        public static TheoryData<Xeption, Type> ServiceExceptions()
        {
            var innerException = new Xeption(GetRandomString());
            innerException.UpsertDataList(key: GetRandomString(), value: GetRandomString());

            return new TheoryData<Xeption, Type>
            {
                {
                    new MapboxPlaceSuggestionValidationException(GetRandomString(), innerException),
                    typeof(IPlaceSuggestionProviderValidationException)
                },
                {
                    new MapboxPlaceSuggestionDependencyValidationException(GetRandomString(), innerException),
                    typeof(IPlaceSuggestionProviderValidationException)
                },
                {
                    new MapboxPlaceSuggestionDependencyException(GetRandomString(), innerException),
                    typeof(IPlaceSuggestionProviderDependencyException)
                },
                {
                    new MapboxPlaceSuggestionServiceException(GetRandomString(), innerException),
                    typeof(IPlaceSuggestionProviderServiceException)
                }
            };
        }

        [Fact]
        public async Task ShouldGetPlaceSuggestionsAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            PlaceSuggestionRequest inputPlaceSuggestionRequest = new Filler<PlaceSuggestionRequest>().Create();
            List<PlaceSuggestion> returnedValue = new Filler<PlaceSuggestion>().Create(count: 3).ToList();
            List<PlaceSuggestion> expectedValue = returnedValue.DeepClone();

            this.mapboxPlaceSuggestionServiceMock.Setup(service =>
                service.RetrievePlaceSuggestionsAsync(inputPlaceSuggestionRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            List<PlaceSuggestion> actualValue =
                await this.mapboxPlaceSuggestionProvider.GetPlaceSuggestionsAsync(
                    inputPlaceSuggestionRequest,
                    cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.mapboxPlaceSuggestionServiceMock.Verify(service =>
                service.RetrievePlaceSuggestionsAsync(inputPlaceSuggestionRequest, cancellationToken),
                    Times.Once);

            this.mapboxPlaceSuggestionServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ServiceExceptions))]
        public async Task ShouldThrowProviderExceptionOnGetIfServiceFailsAsync(
            Xeption serviceException,
            Type expectedExceptionType)
        {
            // given
            PlaceSuggestionRequest somePlaceSuggestionRequest = new Filler<PlaceSuggestionRequest>().Create();

            this.mapboxPlaceSuggestionServiceMock.Setup(service =>
                service.RetrievePlaceSuggestionsAsync(somePlaceSuggestionRequest, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<PlaceSuggestion>> getPlaceSuggestionsTask =
                this.mapboxPlaceSuggestionProvider.GetPlaceSuggestionsAsync(
                    somePlaceSuggestionRequest,
                    TestContext.Current.CancellationToken);

            Xeption actualException =
                await Assert.ThrowsAnyAsync<Xeption>(getPlaceSuggestionsTask.AsTask);

            // then
            actualException.Should().BeAssignableTo(expectedExceptionType);
            actualException.InnerException.Should().BeSameAs(serviceException.InnerException);
            actualException.Data.Should().BeEquivalentTo(serviceException.InnerException.Data);
        }

        [Fact]
        public async Task ShouldGetPlaceAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            PlaceSuggestion inputPlaceSuggestion = new Filler<PlaceSuggestion>().Create();
            Place returnedValue = new Filler<Place>().Create();
            Place expectedValue = returnedValue.DeepClone();

            this.mapboxPlaceSuggestionServiceMock.Setup(service =>
                service.RetrievePlaceAsync(inputPlaceSuggestion, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            Place actualValue =
                await this.mapboxPlaceSuggestionProvider.GetPlaceAsync(
                    inputPlaceSuggestion,
                    cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.mapboxPlaceSuggestionServiceMock.Verify(service =>
                service.RetrievePlaceAsync(inputPlaceSuggestion, cancellationToken),
                    Times.Once);

            this.mapboxPlaceSuggestionServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(ServiceExceptions))]
        public async Task ShouldThrowProviderExceptionOnGetPlaceIfServiceFailsAsync(
            Xeption serviceException,
            Type expectedExceptionType)
        {
            // given
            PlaceSuggestion somePlaceSuggestion = new Filler<PlaceSuggestion>().Create();

            this.mapboxPlaceSuggestionServiceMock.Setup(service =>
                service.RetrievePlaceAsync(somePlaceSuggestion, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Place> getPlaceTask =
                this.mapboxPlaceSuggestionProvider.GetPlaceAsync(
                    somePlaceSuggestion,
                    TestContext.Current.CancellationToken);

            Xeption actualException =
                await Assert.ThrowsAnyAsync<Xeption>(getPlaceTask.AsTask);

            // then
            actualException.Should().BeAssignableTo(expectedExceptionType);
            actualException.InnerException.Should().BeSameAs(serviceException.InnerException);
            actualException.Data.Should().BeEquivalentTo(serviceException.InnerException.Data);
        }

        [Fact]
        public void ShouldDescribeWhatMapboxSupports()
        {
            // given
            var mapboxConfiguration = new MapboxConfiguration();

            var expectedPlaceSuggestionCapabilities = new PlaceSuggestionCapabilities
            {
                IsCenterSupported = true,
                IsBoundsSupported = true,
                MaximumResultCount = 10,
                Attribution = "© Mapbox © OpenStreetMap"
            };

            // when
            var mapboxPlaceSuggestionProvider = new MapboxPlaceSuggestionProvider(
                mapboxConfiguration,
                mapboxSuggestionBroker: new Mock<IMapboxSuggestionBroker>().Object);

            // then
            mapboxPlaceSuggestionProvider.Name.Should().Be("Mapbox");

            mapboxPlaceSuggestionProvider.Capabilities.Should().BeEquivalentTo(
                expectedPlaceSuggestionCapabilities);
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();
    }
}
