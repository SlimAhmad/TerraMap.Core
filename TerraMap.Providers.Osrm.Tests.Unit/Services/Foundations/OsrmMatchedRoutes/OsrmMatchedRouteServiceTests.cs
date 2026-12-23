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
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Osrm.Brokers.Loggings;
using TerraMap.Providers.Osrm.Brokers.Osrms;
using TerraMap.Providers.Osrm.Services.Foundations.OsrmMatchedRoutes;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Osrm.Tests.Unit.Services.Foundations.OsrmMatchedRoutes
{
    public partial class OsrmMatchedRouteServiceTests
    {
        private readonly Mock<IOsrmBroker> osrmBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IOsrmMatchedRouteService osrmMatchedRouteService;

        public OsrmMatchedRouteServiceTests()
        {
            this.osrmBrokerMock = new Mock<IOsrmBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.osrmMatchedRouteService = new OsrmMatchedRouteService(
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

        private static TracePoint CreateTracePoint(DateTimeOffset? recordedAt, double? accuracyInMeters)
        {
            return new TracePoint
            {
                Coordinate = new Coordinate { Latitude = 6.5, Longitude = 3.4 },
                RecordedAt = recordedAt,
                AccuracyInMeters = accuracyInMeters
            };
        }

        private static MatchedRouteRequest CreateMatchedRouteRequest()
        {
            TracePoint tracePoint = CreateTracePoint(recordedAt: null, accuracyInMeters: null);

            return new MatchedRouteRequest
            {
                Points = [tracePoint, tracePoint],
                Profile = RouteProfile.Cycling
            };
        }

        private void VerifyNoOtherCalls()
        {
            this.osrmBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
