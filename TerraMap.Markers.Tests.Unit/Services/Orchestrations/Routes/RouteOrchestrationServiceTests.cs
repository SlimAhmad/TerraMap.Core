// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Linq.Expressions;
using Moq;
using TerraMap.Markers.Brokers.Loggings;
using TerraMap.Markers.Models.Services.Foundations.RouteLayers.Exceptions;
using TerraMap.Markers.Models.Services.Foundations.RouteProgresses.Exceptions;
using TerraMap.Markers.Services.Foundations.RouteLayers;
using TerraMap.Markers.Services.Foundations.RouteProgresses;
using TerraMap.Markers.Services.Orchestrations.Routes;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Markers.Tests.Unit.Services.Orchestrations.Routes
{
    public partial class RouteOrchestrationServiceTests
    {
        private readonly Mock<IRouteProgressService> routeProgressServiceMock;
        private readonly Mock<IRouteLayerService> routeLayerServiceMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IRouteOrchestrationService routeOrchestrationService;

        public RouteOrchestrationServiceTests()
        {
            this.routeProgressServiceMock = new Mock<IRouteProgressService>();
            this.routeLayerServiceMock = new Mock<IRouteLayerService>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.routeOrchestrationService = new RouteOrchestrationService(
                routeProgressService: this.routeProgressServiceMock.Object,
                routeLayerService: this.routeLayerServiceMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new RouteProgressValidationException(GetRandomString(), innerException),
                new RouteLayerValidationException(GetRandomString(), innerException),
                new RouteLayerDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new RouteProgressDependencyException(GetRandomString(), innerException),
                new RouteProgressServiceException(GetRandomString(), innerException),
                new RouteLayerDependencyException(GetRandomString(), innerException),
                new RouteLayerServiceException(GetRandomString(), innerException)
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private void VerifyNoOtherCalls()
        {
            this.routeProgressServiceMock.VerifyNoOtherCalls();
            this.routeLayerServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
