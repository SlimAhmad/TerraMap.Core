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
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Brokers.MatchedRoutes;
using TerraMap.Core.Services.Foundations.MatchedRoutes;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.MatchedRoutes
{
    public partial class MatchedRouteServiceTests
    {
        private readonly Mock<IMatchedRouteBroker> matchedRouteBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IMatchedRouteService matchedRouteService;

        public MatchedRouteServiceTests()
        {
            this.matchedRouteBrokerMock = new Mock<IMatchedRouteBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.matchedRouteService = new MatchedRouteService(
                matchedRouteBroker: this.matchedRouteBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Exception> ProviderFailures()
        {
            return new TheoryData<Exception>
            {
                new FakeMatchedRouteProviderDependencyException(GetRandomString()),
                new FakeMatchedRouteProviderServiceException(GetRandomString())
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

        private static MatchedRouteRequest CreateRandomMatchedRouteRequest()
        {
            return new MatchedRouteRequest
            {
                Points =
                [
                    new TracePoint { Coordinate = CreateRandomCoordinate(), AccuracyInMeters = 5 },
                    new TracePoint { Coordinate = CreateRandomCoordinate(), AccuracyInMeters = 10 }
                ],

                Profile = RouteProfile.Driving
            };
        }

        private static MatchedRouteCapabilities CreateMatchedRouteCapabilities()
        {
            return new MatchedRouteCapabilities
            {
                Profiles = [RouteProfile.Driving],
                MaximumPointCount = 2
            };
        }

        private static List<MatchedRoute> CreateRandomMatchedRoutes() =>
            new Filler<MatchedRoute>().Create(count: GetRandomNumber()).ToList();

        private void SetupCapabilities(MatchedRouteCapabilities matchedRouteCapabilities)
        {
            this.matchedRouteBrokerMock.Setup(broker =>
                broker.GetMatchedRouteCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(matchedRouteCapabilities);
        }

        private void VerifyCapabilitiesCall()
        {
            this.matchedRouteBrokerMock.Verify(broker =>
                broker.GetMatchedRouteCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        private void VerifyNoOtherCalls()
        {
            this.matchedRouteBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
