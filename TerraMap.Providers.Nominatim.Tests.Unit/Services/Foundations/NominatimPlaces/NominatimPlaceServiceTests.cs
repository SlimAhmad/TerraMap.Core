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
using TerraMap.Providers.Nominatim.Brokers.Loggings;
using TerraMap.Providers.Nominatim.Brokers.Nominatims;
using TerraMap.Providers.Nominatim.Models.Brokers.Nominatims;
using TerraMap.Providers.Nominatim.Services.Foundations.NominatimPlaces;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Nominatim.Tests.Unit.Services.Foundations.NominatimPlaces
{
    public partial class NominatimPlaceServiceTests
    {
        private readonly Mock<INominatimBroker> nominatimBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly INominatimPlaceService nominatimPlaceService;

        public NominatimPlaceServiceTests()
        {
            this.nominatimBrokerMock = new Mock<INominatimBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.nominatimPlaceService = new NominatimPlaceService(
                nominatimBroker: this.nominatimBrokerMock.Object,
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

        private static NominatimPlace CreateNominatimPlace(NominatimAddress nominatimAddress)
        {
            return new NominatimPlace
            {
                Lat = 6.5,
                Lon = 3.4,
                Name = GetRandomString(),
                Category = "amenity",
                Type = "hospital",
                DisplayName = GetRandomString(),
                BoundingBox = [6.4, 6.6, 3.3, 3.5],
                Address = nominatimAddress
            };
        }

        private static Address CreateExpectedAddress(NominatimPlace nominatimPlace)
        {
            return new Address
            {
                Text = nominatimPlace.DisplayName,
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

        private static NominatimAddress CreateNominatimAddress()
        {
            return new NominatimAddress
            {
                HouseNumber = "12",
                Road = "Marina Road",
                City = "Lagos",
                State = "Lagos State",
                Postcode = "101001",
                Country = "Nigeria",
                CountryCode = "ng"
            };
        }

        private static Expression<Func<NominatimSearch, bool>> SameNominatimSearchAs(
            NominatimSearch expectedNominatimSearch)
        {
            return actualNominatimSearch =>
                new CompareLogic().Compare(expectedNominatimSearch, actualNominatimSearch).AreEqual;
        }

        private static PlaceRequest CreatePlaceRequest()
        {
            var placeRequest = new PlaceRequest();
            placeRequest.Query = GetRandomString();

            return placeRequest;
        }

        private void VerifyNoOtherCalls()
        {
            this.nominatimBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
