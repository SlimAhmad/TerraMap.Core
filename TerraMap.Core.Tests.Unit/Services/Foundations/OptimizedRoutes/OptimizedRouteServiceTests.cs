// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using System.Threading;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Brokers.OptimizedRoutes;
using TerraMap.Core.Services.Foundations.OptimizedRoutes;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.OptimizedRoutes
{
    public partial class OptimizedRouteServiceTests
    {
        private readonly Mock<IOptimizedRouteBroker> optimizedRouteBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IOptimizedRouteService optimizedRouteService;

        public OptimizedRouteServiceTests()
        {
            this.optimizedRouteBrokerMock = new Mock<IOptimizedRouteBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.optimizedRouteService = new OptimizedRouteService(
                optimizedRouteBroker: this.optimizedRouteBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Exception> ProviderFailures()
        {
            return new TheoryData<Exception>
            {
                new FakeOptimizedRouteProviderDependencyException(GetRandomString()),
                new FakeOptimizedRouteProviderServiceException(GetRandomString())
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

        private static OptimizedRouteRequest CreateRandomOptimizedRouteRequest()
        {
            return new OptimizedRouteRequest
            {
                Stops =
                [
                    CreateRandomCoordinate(),
                    CreateRandomCoordinate(),
                    CreateRandomCoordinate(),
                    CreateRandomCoordinate()
                ],

                Profile = RouteProfile.Driving
            };
        }

        private static OptimizedRouteCapabilities CreateOptimizedRouteCapabilities()
        {
            return new OptimizedRouteCapabilities
            {
                Profiles = [RouteProfile.Driving],
                MaximumStopCount = 4
            };
        }

        private static OptimizedRoute CreateRandomOptimizedRoute() =>
            new Filler<OptimizedRoute>().Create();

        private void SetupCapabilities(OptimizedRouteCapabilities optimizedRouteCapabilities)
        {
            this.optimizedRouteBrokerMock.Setup(broker =>
                broker.GetOptimizedRouteCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(optimizedRouteCapabilities);
        }

        private void VerifyCapabilitiesCall()
        {
            this.optimizedRouteBrokerMock.Verify(broker =>
                broker.GetOptimizedRouteCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        private void VerifyNoOtherCalls()
        {
            this.optimizedRouteBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
