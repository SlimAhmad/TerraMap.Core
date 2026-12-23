// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Brokers.Navigations;
using TerraMap.Core.Services.Foundations.NavigationSessions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.NavigationSessions
{
    public partial class NavigationSessionServiceTests
    {
        private readonly Mock<INavigationBroker> navigationBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly INavigationSessionService navigationSessionService;

        public NavigationSessionServiceTests()
        {
            this.navigationBrokerMock = new Mock<INavigationBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.navigationSessionService = new NavigationSessionService(
                navigationBroker: this.navigationBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Exception> ProviderExceptions()
        {
            return
            [
                new FakeNavigationProviderDependencyException(GetRandomString()),
                new FakeNavigationProviderServiceException(GetRandomString())
            ];
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static NavigationRequest CreateRandomNavigationRequest()
        {
            var navigationRequest = new NavigationRequest();
            navigationRequest.Waypoints = [new Coordinate { Latitude = 6.5, Longitude = 3.4 }];

            return navigationRequest;
        }

        private static NavigationSession CreateRandomNavigationSession() =>
            new Filler<NavigationSession>().WithDates().Create();

        private static NavigationProgress CreateRandomNavigationProgress() =>
            new Filler<NavigationProgress>().WithDates().Create();

        private void VerifyNoOtherCalls()
        {
            this.navigationBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
