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
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Brokers.Loggings;
using TerraMap.Navigation.Brokers.Routes;
using TerraMap.Navigation.Services.Foundations.Routes;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Foundations.Routes
{
    public partial class RouteServiceTests
    {
        private readonly Mock<IRouteBroker> routeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IRouteService routeService;

        public RouteServiceTests()
        {
            this.routeBrokerMock = new Mock<IRouteBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.routeService = new RouteService(
                routeBroker: this.routeBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Exception> ProviderFailures()
        {
            return new TheoryData<Exception>
            {
                new FakeRouteProviderDependencyException(GetRandomString()),
                new FakeRouteProviderServiceException(GetRandomString())
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static int GetRandomNumber() =>
            new IntRange(min: 2, max: 10).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static double GetRandomDegrees() =>
            new DoubleRange(minValue: -80, maxValue: 80).GetValue();

        private static Coordinate CreateRandomCoordinate() =>
            new Coordinate { Latitude = GetRandomDegrees(), Longitude = GetRandomDegrees() };

        private static RouteRequest CreateRandomRouteRequest()
        {
            return new RouteRequest
            {
                Waypoints = Enumerable.Range(start: 0, count: GetRandomNumber())
                    .Select(_ => CreateRandomCoordinate())
                        .ToList(),

                Profile = RouteProfile.Driving,
                Language = GetRandomString()
            };
        }

        private static RouteCapabilities CreateRouteCapabilities()
        {
            return new RouteCapabilities
            {
                Profiles = [RouteProfile.Driving],
                MaximumWaypointCount = 10
            };
        }

        private static List<Route> CreateRandomRoutes() =>
            new Filler<Route>().Create(count: GetRandomNumber()).ToList();

        private void SetupCapabilities(RouteCapabilities routeCapabilities)
        {
            this.routeBrokerMock.Setup(broker =>
                broker.GetRouteCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(routeCapabilities);
        }

        private void VerifyCapabilitiesCall()
        {
            this.routeBrokerMock.Verify(broker =>
                broker.GetRouteCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        private void VerifyNoOtherCalls()
        {
            this.routeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
