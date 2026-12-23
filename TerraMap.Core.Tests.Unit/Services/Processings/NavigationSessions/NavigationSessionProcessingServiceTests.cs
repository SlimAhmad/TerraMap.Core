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
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Models.Services.Foundations.NavigationSessions.Exceptions;
using TerraMap.Core.Services.Foundations.NavigationSessions;
using TerraMap.Core.Services.Processings.NavigationSessions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Processings.NavigationSessions
{
    public partial class NavigationSessionProcessingServiceTests
    {
        private readonly Mock<INavigationSessionService> navigationSessionServiceMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly INavigationSessionProcessingService navigationSessionProcessingService;

        public NavigationSessionProcessingServiceTests()
        {
            this.navigationSessionServiceMock = new Mock<INavigationSessionService>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.navigationSessionProcessingService = new NavigationSessionProcessingService(
                navigationSessionService: this.navigationSessionServiceMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new NavigationSessionValidationException(GetRandomString(), innerException),
                new NavigationSessionDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new NavigationSessionDependencyException(GetRandomString(), innerException),
                new NavigationSessionServiceException(GetRandomString(), innerException)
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
            this.navigationSessionServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
