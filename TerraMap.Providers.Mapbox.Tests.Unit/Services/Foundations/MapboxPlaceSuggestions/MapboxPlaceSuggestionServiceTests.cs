// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using KellermanSoftware.CompareNetObjects;
using Moq;
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxPlaceSuggestions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxPlaceSuggestions
{
    public partial class MapboxPlaceSuggestionServiceTests
    {
        private readonly Mock<IMapboxSuggestionBroker> mapboxSuggestionBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IMapboxPlaceSuggestionService mapboxPlaceSuggestionService;

        public MapboxPlaceSuggestionServiceTests()
        {
            this.mapboxSuggestionBrokerMock = new Mock<IMapboxSuggestionBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.mapboxPlaceSuggestionService = new MapboxPlaceSuggestionService(
                mapboxSuggestionBroker: this.mapboxSuggestionBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Exception> CriticalDependencyExceptions()
        {
            return new TheoryData<Exception>
            {
                CreateHttpRequestException(statusCode: null),
                CreateHttpRequestException(HttpStatusCode.Unauthorized),
                CreateHttpRequestException(HttpStatusCode.Forbidden),
                CreateHttpRequestException(HttpStatusCode.NotFound)
            };
        }

        public static TheoryData<Exception> DependencyExceptions()
        {
            return new TheoryData<Exception>
            {
                CreateHttpRequestException(HttpStatusCode.TooManyRequests),
                CreateHttpRequestException(HttpStatusCode.InternalServerError),
                new JsonException(GetRandomString())
            };
        }

        private static HttpRequestException CreateHttpRequestException(HttpStatusCode? statusCode) =>
            new HttpRequestException(GetRandomString(), inner: null, statusCode);

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static Expression<Func<MapboxSearch, bool>> SameMapboxSearchAs(
            MapboxSearch expectedMapboxSearch)
        {
            return actualMapboxSearch =>
                new CompareLogic().Compare(expectedMapboxSearch, actualMapboxSearch).AreEqual;
        }

        private static PlaceSuggestionRequest CreatePlaceSuggestionRequest() =>
            new PlaceSuggestionRequest { Query = GetRandomString(), Language = GetRandomString() };

        private static PlaceSuggestion CreatePlaceSuggestion() =>
            new Filler<PlaceSuggestion>().Create();

        private static MapboxSuggestion CreateMapboxSuggestion(bool isPlace)
        {
            MapboxSuggestion mapboxSuggestion = new Filler<MapboxSuggestion>().Create();
            mapboxSuggestion.IsPlace = isPlace;

            return mapboxSuggestion;
        }

        private void VerifyNoOtherCalls()
        {
            this.mapboxSuggestionBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
