// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Valhalla.Brokers.Loggings;
using TerraMap.Providers.Valhalla.Brokers.Valhallas;
using TerraMap.Providers.Valhalla.Models.Brokers.Valhallas;
using TerraMap.Providers.Valhalla.Services.Foundations.ValhallaRouteMatrices;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Valhalla.Tests.Unit.Services.Foundations.ValhallaRouteMatrices
{
    public partial class ValhallaRouteMatrixServiceTests
    {
        private readonly Mock<IValhallaBroker> valhallaBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IValhallaRouteMatrixService valhallaRouteMatrixService;

        public ValhallaRouteMatrixServiceTests()
        {
            this.valhallaBrokerMock = new Mock<IValhallaBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.valhallaRouteMatrixService = new ValhallaRouteMatrixService(
                valhallaBroker: this.valhallaBrokerMock.Object,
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

        private static RouteMatrixRequest CreateRouteMatrixRequest()
        {
            return new RouteMatrixRequest
            {
                Origins =
                [
                    new Coordinate { Latitude = 6.5, Longitude = 3.4 },
                    new Coordinate { Latitude = -6.25, Longitude = -0.0000001 }
                ],

                Destinations = [new Coordinate { Latitude = 6.6, Longitude = 3.5 }],
                Profile = RouteProfile.Cycling
            };
        }

        private static Expression<Func<ValhallaMatrixRequest, bool>> SameValhallaMatrixRequestAs(
            ValhallaMatrixRequest expectedValhallaMatrixRequest)
        {
            return actualValhallaMatrixRequest =>
                IsSame(actualValhallaMatrixRequest, expectedValhallaMatrixRequest);
        }

        private static bool IsSame(ValhallaMatrixRequest actual, ValhallaMatrixRequest expected) =>
            JsonSerializer.Serialize(actual) == JsonSerializer.Serialize(expected);

        private void VerifyNoOtherCalls()
        {
            this.valhallaBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
