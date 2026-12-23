// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Brokers.Loggings;
using TerraMap.Navigation.Models.Services.Foundations.Trips;
using TerraMap.Navigation.Models.Services.Processings.Routes.Exceptions;
using TerraMap.Navigation.Models.Services.Processings.Trips.Exceptions;
using TerraMap.Navigation.Services.Orchestrations.TripPlannings;
using TerraMap.Navigation.Services.Processings.Routes;
using TerraMap.Navigation.Services.Processings.Trips;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Orchestrations.TripPlannings
{
    public partial class TripPlanningOrchestrationServiceTests
    {
        private readonly Mock<IRouteProcessingService> routeProcessingServiceMock;
        private readonly Mock<ITripProcessingService> tripProcessingServiceMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ITripPlanningOrchestrationService tripPlanningOrchestrationService;

        public TripPlanningOrchestrationServiceTests()
        {
            this.routeProcessingServiceMock = new Mock<IRouteProcessingService>();
            this.tripProcessingServiceMock = new Mock<ITripProcessingService>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.tripPlanningOrchestrationService = new TripPlanningOrchestrationService(
                routeProcessingService: this.routeProcessingServiceMock.Object,
                tripProcessingService: this.tripProcessingServiceMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new RouteProcessingDependencyValidationException(GetRandomString(), innerException),
                new TripProcessingValidationException(GetRandomString(), innerException),
                new TripProcessingDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new RouteProcessingDependencyException(GetRandomString(), innerException),
                new RouteProcessingServiceException(GetRandomString(), innerException),
                new TripProcessingDependencyException(GetRandomString(), innerException),
                new TripProcessingServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static int GetRandomNumber() =>
            new IntRange(min: 2, max: 10).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static Trip CreateRandomTrip()
        {
            var navigationRequest = new NavigationRequest
            {
                Waypoints =
                [
                    new Coordinate { Latitude = 0, Longitude = 0.01 },
                    new Coordinate { Latitude = 0.01, Longitude = 0.01 }
                ],

                Profile = RouteProfile.Cycling,
                Language = GetRandomString()
            };

            var location = new Location
            {
                Coordinate = new Coordinate { Latitude = 0.001, Longitude = 0.002 },
                RecordedAt = DateTimeOffset.UtcNow
            };

            return new Trip
            {
                Id = Guid.NewGuid(),
                Request = navigationRequest,
                Location = location
            };
        }

        private static Trip CreateTripOnRoute()
        {
            Trip trip = CreateRandomTrip();
            trip.Route = CreateRoute(legCount: 2);

            return trip;
        }

        private static Route CreateRoute(int legCount)
        {
            var route = new Route();

            route.Legs = Enumerable.Range(start: 0, legCount)
                .Select(_ => new RouteLeg { DistanceInMeters = 1000, Duration = TimeSpan.FromMinutes(1) })
                    .ToList();

            return route;
        }

        private void VerifyNoOtherCalls()
        {
            this.routeProcessingServiceMock.VerifyNoOtherCalls();
            this.tripProcessingServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
