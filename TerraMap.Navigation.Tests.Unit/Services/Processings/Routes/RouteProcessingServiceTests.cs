// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Moq;
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Brokers.Loggings;
using TerraMap.Navigation.Models.Services.Foundations.Routes.Exceptions;
using TerraMap.Navigation.Services.Foundations.Routes;
using TerraMap.Navigation.Services.Processings.Routes;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Processings.Routes
{
    public partial class RouteProcessingServiceTests
    {
        private readonly Mock<IRouteService> routeServiceMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IRouteProcessingService routeProcessingService;

        public RouteProcessingServiceTests()
        {
            this.routeServiceMock = new Mock<IRouteService>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.routeProcessingService = new RouteProcessingService(
                routeService: this.routeServiceMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new RouteValidationException(GetRandomString(), innerException),
                new RouteDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new RouteDependencyException(GetRandomString(), innerException),
                new RouteServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static int GetRandomNumber() =>
            new IntRange(min: 2, max: 10).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static RouteRequest CreateRandomRouteRequest() =>
            new Filler<RouteRequest>().Create();

        private static List<Route> CreateRandomRoutes() =>
            new Filler<Route>().Create(count: GetRandomNumber()).ToList();

        private void VerifyNoOtherCalls()
        {
            this.routeServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
