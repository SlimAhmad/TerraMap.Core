// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Linq.Expressions;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Markers.Brokers.Loggings;
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements;
using TerraMap.Markers.Models.Services.Orchestrations.Markers.Exceptions;
using TerraMap.Markers.Models.Services.Orchestrations.Routes.Exceptions;
using TerraMap.Markers.Services.Coordinations.Markers;
using TerraMap.Markers.Services.Orchestrations.Markers;
using TerraMap.Markers.Services.Orchestrations.Routes;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Markers.Tests.Unit.Services.Coordinations.Markers
{
    public partial class MarkerCoordinationServiceTests
    {
        private readonly Mock<IMarkerOrchestrationService> markerOrchestrationServiceMock;
        private readonly Mock<IRouteOrchestrationService> routeOrchestrationServiceMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IMarkerCoordinationService markerCoordinationService;

        public MarkerCoordinationServiceTests()
        {
            this.markerOrchestrationServiceMock = new Mock<IMarkerOrchestrationService>();
            this.routeOrchestrationServiceMock = new Mock<IRouteOrchestrationService>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.markerCoordinationService = new MarkerCoordinationService(
                markerOrchestrationService: this.markerOrchestrationServiceMock.Object,
                routeOrchestrationService: this.routeOrchestrationServiceMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new MarkerOrchestrationDependencyValidationException(GetRandomString(), innerException),
                new RouteOrchestrationDependencyValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new MarkerOrchestrationDependencyException(GetRandomString(), innerException),
                new MarkerOrchestrationServiceException(GetRandomString(), innerException),
                new RouteOrchestrationDependencyException(GetRandomString(), innerException),
                new RouteOrchestrationServiceException(GetRandomString(), innerException)
            };
        }

        private static MarkerFrame CreateMarkerFrame(bool isMoving)
        {
            return new MarkerFrame
            {
                Markers = [new MarkerAnnotation { Id = GetRandomString() }],
                MovementDuration = TimeSpan.FromSeconds(2),
                IsMoving = isMoving
            };
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private void VerifyNoOtherCalls()
        {
            this.markerOrchestrationServiceMock.VerifyNoOtherCalls();
            this.routeOrchestrationServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
