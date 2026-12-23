// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Osrm.Brokers.Loggings;
using TerraMap.Providers.Osrm.Brokers.Osrms;
using TerraMap.Providers.Osrm.Services.Foundations.OsrmOptimizedRoutes;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Osrm.Tests.Unit.Services.Foundations.OsrmOptimizedRoutes
{
    public partial class OsrmOptimizedRouteServiceTests
    {
        private readonly Mock<IOsrmBroker> osrmBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IOsrmOptimizedRouteService osrmOptimizedRouteService;

        public OsrmOptimizedRouteServiceTests()
        {
            this.osrmBrokerMock = new Mock<IOsrmBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.osrmOptimizedRouteService = new OsrmOptimizedRouteService(
                osrmBroker: this.osrmBrokerMock.Object,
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

        private static OptimizedRouteRequest CreateOptimizedRouteRequest()
        {
            return new OptimizedRouteRequest
            {
                Stops =
                [
                    new Coordinate { Latitude = 6.5, Longitude = 3.4 },
                    new Coordinate { Latitude = -6.25, Longitude = -0.0000001 },
                    new Coordinate { Latitude = 6.6, Longitude = 3.5 }
                ],

                Profile = RouteProfile.Cycling,
                Language = "fr-FR"
            };
        }

        private void VerifyNoOtherCalls()
        {
            this.osrmBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
