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
using KellermanSoftware.CompareNetObjects;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Services.Foundations.MapboxTrips;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Foundations.MapboxTrips
{
    public partial class MapboxTripServiceTests
    {
        private readonly Mock<IMapboxTripBroker> mapboxTripBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IMapboxTripService mapboxTripService;

        public MapboxTripServiceTests()
        {
            this.mapboxTripBrokerMock = new Mock<IMapboxTripBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.mapboxTripService = new MapboxTripService(
                mapboxTripBroker: this.mapboxTripBrokerMock.Object,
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

        private static Expression<Func<MapboxTrip, bool>> SameMapboxTripAs(MapboxTrip expectedMapboxTrip)
        {
            return actualMapboxTrip =>
                new CompareLogic().Compare(expectedMapboxTrip, actualMapboxTrip).AreEqual;
        }

        private static NavigationRequest CreateNavigationRequest()
        {
            return new NavigationRequest
            {
                Waypoints =
                [
                    new Coordinate { Latitude = 6.5, Longitude = 3.4 },
                    new Coordinate { Latitude = 6.6, Longitude = 3.5 }
                ],

                Profile = RouteProfile.Driving,
                Language = GetRandomString()
            };
        }

        private static MapboxTrip CreateMapboxTrip(NavigationRequest navigationRequest)
        {
            return new MapboxTrip
            {
                Id = Guid.NewGuid(),
                Request = navigationRequest,
                Coordinates = "3.4,6.5;3.5,6.6",
                StartedDate = DateTimeOffset.UtcNow,

                RouteResponse = new MapboxRouteResponse
                {
                    Code = "Ok",
                    Routes = [CreateMapboxRoute(legCount: 1)]
                }
            };
        }

        private static MapboxRoute CreateMapboxRoute(int legCount)
        {
            var mapboxRoute = new MapboxRoute
            {
                Distance = 1200,
                Duration = 90,
                Geometry = CreateMapboxGeometry(),
                Legs = new List<MapboxLeg>()
            };

            for (int index = 0; index < legCount; index++)
            {
                mapboxRoute.Legs.Add(new MapboxLeg
                {
                    Distance = 1200,
                    Duration = 90,
                    Steps = [CreateMapboxStep("depart"), CreateMapboxStep("turn"), CreateMapboxStep("arrive")]
                });
            }

            return mapboxRoute;
        }

        private static MapboxStep CreateMapboxStep(string maneuverType)
        {
            return new MapboxStep
            {
                Distance = 400,
                Duration = 30,
                Name = GetRandomString(),
                Geometry = CreateMapboxGeometry(),

                Maneuver = new MapboxManeuver
                {
                    Location = [3.4, 6.5],
                    Type = maneuverType,
                    Instruction = GetRandomString()
                }
            };
        }

        private static MapboxGeometry CreateMapboxGeometry() =>
            new MapboxGeometry { Coordinates = [[3.4, 6.5], [3.5, 6.6]] };

        private void VerifyNoOtherCalls()
        {
            this.mapboxTripBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
