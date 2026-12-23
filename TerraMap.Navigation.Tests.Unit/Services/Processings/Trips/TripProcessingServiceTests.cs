// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Brokers.DateTimes;
using TerraMap.Navigation.Brokers.Geometries;
using TerraMap.Navigation.Brokers.Loggings;
using TerraMap.Navigation.Models.Brokers.Geometries;
using TerraMap.Navigation.Models.Services.Foundations.Trips;
using TerraMap.Navigation.Models.Services.Foundations.Trips.Exceptions;
using TerraMap.Navigation.Services.Foundations.Trips;
using TerraMap.Navigation.Services.Processings.Trips;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Processings.Trips
{
    public partial class TripProcessingServiceTests
    {
        private readonly Mock<ITripService> tripServiceMock;
        private readonly Mock<IGeometryBroker> geometryBrokerMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ITripProcessingService tripProcessingService;

        public TripProcessingServiceTests()
        {
            this.tripServiceMock = new Mock<ITripService>();
            this.geometryBrokerMock = new Mock<IGeometryBroker>();
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.tripProcessingService = new TripProcessingService(
                tripService: this.tripServiceMock.Object,
                geometryBroker: this.geometryBrokerMock.Object,
                dateTimeBroker: this.dateTimeBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new TripValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new TripDependencyException(GetRandomString(), innerException),
                new TripServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static int GetRandomNumber() =>
            new IntRange(min: 2, max: 10).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static Location CreateRandomLocation()
        {
            return new Location
            {
                Coordinate = new Coordinate { Latitude = 0.001, Longitude = 0.002 },
                RecordedAt = DateTimeOffset.UtcNow
            };
        }

        private void SetupPosition(Trip trip, double distanceFromStart, double distanceFromRoute)
        {
            var routePosition = new RoutePosition
            {
                Coordinate = new Coordinate { Latitude = 0, Longitude = 0.002 },
                DistanceFromStartInMeters = distanceFromStart,
                DistanceFromRouteInMeters = distanceFromRoute
            };

            this.tripServiceMock.Setup(service =>
                service.RetrieveTripByIdAsync(trip.Id, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(trip);

            this.tripServiceMock.Setup(service =>
                service.ModifyTripAsync(trip, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(trip);

            this.geometryBrokerMock.Setup(broker =>
                broker.GetLengthInMetersAsync(trip.Route.Path))
                    .ReturnsAsync(2000);

            this.geometryBrokerMock.Setup(broker =>
                broker.GetRoutePositionAsync(
                    trip.Route.Path,
                    It.IsAny<Coordinate>(),
                    It.IsAny<double>(),
                    It.IsAny<double>()))
                        .ReturnsAsync(routePosition);
        }

        // One leg with 1000 meters straight on, a left turn and another 1000 meters.
        private static Trip CreateRandomTrip()
        {
            var path = new LineString();

            path.Coordinates =
            [
                new Coordinate { Latitude = 0, Longitude = 0 },
                new Coordinate { Latitude = 0, Longitude = 0.009 },
                new Coordinate { Latitude = 0.009, Longitude = 0.009 }
            ];

            var routeLeg = new RouteLeg();

            routeLeg.Steps =
            [
                new RouteStep
                {
                    DistanceInMeters = 1000,
                    Duration = TimeSpan.FromSeconds(100),
                    ManeuverType = RouteManeuverType.Depart
                },
                new RouteStep
                {
                    DistanceInMeters = 1000,
                    Duration = TimeSpan.FromSeconds(200),
                    RoadName = "Main Street",
                    ManeuverType = RouteManeuverType.Turn,
                    ManeuverDirection = RouteManeuverDirection.Left
                },
                new RouteStep { ManeuverType = RouteManeuverType.Arrive }
            ];

            var navigationRequest = new NavigationRequest();
            navigationRequest.Language = GetRandomString();

            var tripSettings = new TripSettings
            {
                MaximumRouteDistanceInMeters = 50,
                OffRouteLocationCount = 2,
                ArrivalDistanceInMeters = 25,
                InstructionDistancesInMeters = [500, 50]
            };

            return new Trip
            {
                Id = Guid.NewGuid(),
                Request = navigationRequest,
                Route = new Route { Path = path, Legs = [routeLeg] },
                Settings = tripSettings
            };
        }

        private void VerifyNoOtherCalls()
        {
            this.tripServiceMock.VerifyNoOtherCalls();
            this.geometryBrokerMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
