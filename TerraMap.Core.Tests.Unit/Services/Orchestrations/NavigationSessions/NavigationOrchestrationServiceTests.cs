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
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Models.Services.Processings.Locations.Exceptions;
using TerraMap.Core.Models.Services.Processings.NavigationSessions.Exceptions;
using TerraMap.Core.Models.Services.Processings.Routes.Exceptions;
using TerraMap.Core.Services.Orchestrations.NavigationSessions;
using TerraMap.Core.Services.Processings.Locations;
using TerraMap.Core.Services.Processings.NavigationSessions;
using TerraMap.Core.Services.Processings.Routes;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Orchestrations.NavigationSessions
{
    public partial class NavigationOrchestrationServiceTests
    {
        private readonly Mock<ILocationProcessingService> locationProcessingServiceMock;
        private readonly Mock<INavigationSessionProcessingService> navigationSessionProcessingServiceMock;
        private readonly Mock<IRouteProcessingService> routeProcessingServiceMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly INavigationOrchestrationService navigationOrchestrationService;

        public NavigationOrchestrationServiceTests()
        {
            this.locationProcessingServiceMock = new Mock<ILocationProcessingService>();
            this.navigationSessionProcessingServiceMock = new Mock<INavigationSessionProcessingService>();
            this.routeProcessingServiceMock = new Mock<IRouteProcessingService>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.navigationOrchestrationService = new NavigationOrchestrationService(
                locationProcessingService: this.locationProcessingServiceMock.Object,
                navigationSessionProcessingService: this.navigationSessionProcessingServiceMock.Object,
                routeProcessingService: this.routeProcessingServiceMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new LocationProcessingDependencyValidationException(GetRandomString(), innerException),
                new NavigationSessionProcessingDependencyValidationException(GetRandomString(), innerException),
                new RouteProcessingDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new LocationProcessingDependencyException(GetRandomString(), innerException),
                new LocationProcessingServiceException(GetRandomString(), innerException),
                new NavigationSessionProcessingDependencyException(GetRandomString(), innerException),
                new NavigationSessionProcessingServiceException(GetRandomString(), innerException),
                new RouteProcessingDependencyException(GetRandomString(), innerException),
                new RouteProcessingServiceException(GetRandomString(), innerException)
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

        private void VerifyNoOtherCalls()
        {
            this.locationProcessingServiceMock.VerifyNoOtherCalls();
            this.navigationSessionProcessingServiceMock.VerifyNoOtherCalls();
            this.routeProcessingServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
