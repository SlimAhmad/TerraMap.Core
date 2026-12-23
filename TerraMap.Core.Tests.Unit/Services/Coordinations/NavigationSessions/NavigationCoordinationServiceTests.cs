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
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Models.Services.Orchestrations.NavigationSessions.Exceptions;
using TerraMap.Core.Models.Services.Orchestrations.Places.Exceptions;
using TerraMap.Core.Services.Coordinations.NavigationSessions;
using TerraMap.Core.Services.Orchestrations.NavigationSessions;
using TerraMap.Core.Services.Orchestrations.Places;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Coordinations.NavigationSessions
{
    public partial class NavigationCoordinationServiceTests
    {
        private readonly Mock<INavigationOrchestrationService> navigationOrchestrationServiceMock;
        private readonly Mock<IPlaceOrchestrationService> placeOrchestrationServiceMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly INavigationCoordinationService navigationCoordinationService;

        public NavigationCoordinationServiceTests()
        {
            this.navigationOrchestrationServiceMock = new Mock<INavigationOrchestrationService>();
            this.placeOrchestrationServiceMock = new Mock<IPlaceOrchestrationService>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.navigationCoordinationService = new NavigationCoordinationService(
                navigationOrchestrationService: this.navigationOrchestrationServiceMock.Object,
                placeOrchestrationService: this.placeOrchestrationServiceMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new NavigationOrchestrationValidationException(GetRandomString(), innerException),
                new NavigationOrchestrationDependencyValidationException(GetRandomString(), innerException),
                new PlaceOrchestrationDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new NavigationOrchestrationDependencyException(GetRandomString(), innerException),
                new NavigationOrchestrationServiceException(GetRandomString(), innerException),
                new PlaceOrchestrationDependencyException(GetRandomString(), innerException),
                new PlaceOrchestrationServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static int GetRandomNumber() =>
            new IntRange(min: 2, max: 10).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static NavigationRequest CreateRandomNavigationRequest()
        {
            return new NavigationRequest
            {
                Waypoints = [new Coordinate { Latitude = 6.5, Longitude = 3.4 }],
                Profile = RouteProfile.Cycling,
                Language = GetRandomString()
            };
        }

        private static NavigationSession CreateRandomNavigationSession() =>
            new Filler<NavigationSession>().WithDates().Create();

        private static NavigationProgress CreateRandomNavigationProgress()
        {
            NavigationProgress navigationProgress = new Filler<NavigationProgress>().WithDates().Create();
            navigationProgress.Status = NavigationStatus.OnRoute;

            return navigationProgress;
        }

        private static PlaceRequest CreateRandomPlaceRequest() =>
            new Filler<PlaceRequest>().Create();

        private static Route CreateRandomRoute() =>
            new Filler<Route>().Create();

        private void VerifyNoOtherCalls()
        {
            this.navigationOrchestrationServiceMock.VerifyNoOtherCalls();
            this.placeOrchestrationServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
