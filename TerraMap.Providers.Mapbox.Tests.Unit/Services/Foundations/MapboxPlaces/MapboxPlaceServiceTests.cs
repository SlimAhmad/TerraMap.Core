// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using KellermanSoftware.CompareNetObjects;
using Moq;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Places;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxPlaces;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxPlaces
{
    public partial class MapboxPlaceServiceTests
    {
        private readonly Mock<IMapboxBroker> mapboxBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IMapboxPlaceService mapboxPlaceService;

        public MapboxPlaceServiceTests()
        {
            this.mapboxBrokerMock = new Mock<IMapboxBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.mapboxPlaceService = new MapboxPlaceService(
                mapboxBroker: this.mapboxBrokerMock.Object,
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
                CreateHttpRequestException(HttpStatusCode.ServiceUnavailable),
                new JsonException(GetRandomString())
            };
        }

        private static HttpRequestException CreateHttpRequestException(HttpStatusCode? statusCode) =>
            new HttpRequestException(GetRandomString(), inner: null, statusCode);

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static MapboxFeatureResponse CreateMapboxFeatureResponse(params MapboxFeature[] mapboxFeatures)
        {
            var mapboxFeatureResponse = new MapboxFeatureResponse();
            mapboxFeatureResponse.Features = [.. mapboxFeatures];

            return mapboxFeatureResponse;
        }

        private static MapboxFeature CreateMapboxFeature(MapboxFeatureContext mapboxFeatureContext)
        {
            var mapboxFeature = new MapboxFeature();

            mapboxFeature.Properties = new MapboxFeatureProperties
            {
                Name = GetRandomString(),
                FullAddress = GetRandomString(),
                Coordinates = new MapboxPosition { Longitude = 3.4, Latitude = 6.5 },
                Bbox = [3.3, 6.4, 3.5, 6.6],
                Context = mapboxFeatureContext
            };

            return mapboxFeature;
        }

        private static Address CreateExpectedAddress(MapboxFeature mapboxFeature)
        {
            return new Address
            {
                Text = mapboxFeature.Properties.FullAddress,
                HouseNumber = "12",
                Street = "Marina Road",
                City = "Lagos",
                Region = "Lagos State",
                PostalCode = "101001",
                Country = "Nigeria",
                CountryCode = "NG",
                Coordinate = new Coordinate { Latitude = 6.5, Longitude = 3.4 },
                Bounds = new CoordinateBounds { South = 6.4, West = 3.3, North = 6.6, East = 3.5 }
            };
        }

        private static MapboxFeatureContext CreateMapboxFeatureContext()
        {
            return new MapboxFeatureContext
            {
                Address = new MapboxContextPart { AddressNumber = "12", StreetName = "Marina Road" },
                Postcode = new MapboxContextPart { Name = "101001" },
                Place = new MapboxContextPart { Name = "Lagos" },
                Region = new MapboxContextPart { Name = "Lagos State" },
                Country = new MapboxContextPart { Name = "Nigeria", CountryCode = "ng" }
            };
        }

        private static Expression<Func<MapboxSearch, bool>> SameMapboxSearchAs(
            MapboxSearch expectedMapboxSearch)
        {
            return actualMapboxSearch =>
                new CompareLogic().Compare(expectedMapboxSearch, actualMapboxSearch).AreEqual;
        }

        private static PlaceRequest CreatePlaceRequest()
        {
            var placeRequest = new PlaceRequest();
            placeRequest.Query = GetRandomString();

            return placeRequest;
        }

        private void VerifyNoOtherCalls()
        {
            this.mapboxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
