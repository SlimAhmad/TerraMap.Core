// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using System.Threading;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Brokers.RouteMatrices;
using TerraMap.Core.Services.Foundations.RouteMatrices;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.RouteMatrices
{
    public partial class RouteMatrixServiceTests
    {
        private readonly Mock<IRouteMatrixBroker> routeMatrixBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IRouteMatrixService routeMatrixService;

        public RouteMatrixServiceTests()
        {
            this.routeMatrixBrokerMock = new Mock<IRouteMatrixBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.routeMatrixService = new RouteMatrixService(
                routeMatrixBroker: this.routeMatrixBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Exception> ProviderFailures()
        {
            return new TheoryData<Exception>
            {
                new FakeRouteMatrixProviderDependencyException(GetRandomString()),
                new FakeRouteMatrixProviderServiceException(GetRandomString())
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

        private static RouteMatrixRequest CreateRandomRouteMatrixRequest()
        {
            return new RouteMatrixRequest
            {
                Origins = [CreateRandomCoordinate(), CreateRandomCoordinate(), CreateRandomCoordinate()],
                Destinations = [CreateRandomCoordinate()],
                Profile = RouteProfile.Driving
            };
        }

        private static RouteMatrixCapabilities CreateRouteMatrixCapabilities()
        {
            return new RouteMatrixCapabilities
            {
                Profiles = [RouteProfile.Driving],
                MaximumCoordinateCount = 4
            };
        }

        private static RouteMatrix CreateRandomRouteMatrix() =>
            new Filler<RouteMatrix>().Create();

        private void SetupCapabilities(RouteMatrixCapabilities routeMatrixCapabilities)
        {
            this.routeMatrixBrokerMock.Setup(broker =>
                broker.GetRouteMatrixCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(routeMatrixCapabilities);
        }

        private void VerifyCapabilitiesCall()
        {
            this.routeMatrixBrokerMock.Verify(broker =>
                broker.GetRouteMatrixCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        private void VerifyNoOtherCalls()
        {
            this.routeMatrixBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
