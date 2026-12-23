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
using TerraMap.Navigation.Models.Services.Orchestrations.TripGuidances.Exceptions;
using TerraMap.Navigation.Models.Services.Orchestrations.TripPlannings.Exceptions;
using TerraMap.Navigation.Services.Coordinations.Trips;
using TerraMap.Navigation.Services.Orchestrations.TripGuidances;
using TerraMap.Navigation.Services.Orchestrations.TripPlannings;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Coordinations.Trips
{
    public partial class TripCoordinationServiceTests
    {
        private readonly Mock<ITripGuidanceOrchestrationService> tripGuidanceOrchestrationServiceMock;
        private readonly Mock<ITripPlanningOrchestrationService> tripPlanningOrchestrationServiceMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ITripCoordinationService tripCoordinationService;

        public TripCoordinationServiceTests()
        {
            this.tripGuidanceOrchestrationServiceMock = new Mock<ITripGuidanceOrchestrationService>();
            this.tripPlanningOrchestrationServiceMock = new Mock<ITripPlanningOrchestrationService>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.tripCoordinationService = new TripCoordinationService(
                tripGuidanceOrchestrationService: this.tripGuidanceOrchestrationServiceMock.Object,
                tripPlanningOrchestrationService: this.tripPlanningOrchestrationServiceMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new TripGuidanceOrchestrationDependencyValidationException(GetRandomString(), innerException),
                new TripPlanningOrchestrationDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new TripGuidanceOrchestrationDependencyException(GetRandomString(), innerException),
                new TripGuidanceOrchestrationServiceException(GetRandomString(), innerException),
                new TripPlanningOrchestrationDependencyException(GetRandomString(), innerException),
                new TripPlanningOrchestrationServiceException(GetRandomString(), innerException)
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

        public static TheoryData<Xeption> RerouteExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new TripPlanningOrchestrationDependencyValidationException(GetRandomString(), innerException),
                new TripPlanningOrchestrationDependencyException(GetRandomString(), innerException),
                new TripPlanningOrchestrationServiceException(GetRandomString(), innerException)
            };
        }

        private void VerifyNoOtherCalls()
        {
            this.tripGuidanceOrchestrationServiceMock.VerifyNoOtherCalls();
            this.tripPlanningOrchestrationServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
