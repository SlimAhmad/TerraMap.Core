// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Navigation.Models.Services.Foundations.Trips;
using Xeptions;

namespace TerraMap.Navigation.Tests.Unit.Services.Coordinations.Trips
{
    public partial class TripCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldAdvanceTripByIdAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Trip guidedTrip = CreateRandomTrip();
            guidedTrip.Status = NavigationStatus.OnRoute;
            Trip reroutedTrip = CreateRandomTrip();

            this.tripGuidanceOrchestrationServiceMock.Setup(service =>
                service.GuideTripByIdAsync(guidedTrip.Id, cancellationToken))
                    .ReturnsAsync(guidedTrip);

            this.tripPlanningOrchestrationServiceMock.Setup(service =>
                service.RerouteTripAsync(guidedTrip, cancellationToken))
                    .ReturnsAsync(reroutedTrip);

            // when
            Trip actualTrip =
                await this.tripCoordinationService.AdvanceTripByIdAsync(guidedTrip.Id, cancellationToken);

            // then
            actualTrip.Should().BeSameAs(guidedTrip);

            this.tripGuidanceOrchestrationServiceMock.Verify(service =>
                service.GuideTripByIdAsync(guidedTrip.Id, cancellationToken),
                    Times.Once);

            this.tripPlanningOrchestrationServiceMock.Verify(service =>
                service.RerouteTripAsync(guidedTrip, cancellationToken),
                    Times.Never);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRerouteTripOnAdvanceIfTravellerIsOffRouteAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Trip guidedTrip = CreateRandomTrip();
            guidedTrip.Status = NavigationStatus.OffRoute;
            Trip reroutedTrip = CreateRandomTrip();

            this.tripGuidanceOrchestrationServiceMock.Setup(service =>
                service.GuideTripByIdAsync(guidedTrip.Id, cancellationToken))
                    .ReturnsAsync(guidedTrip);

            this.tripPlanningOrchestrationServiceMock.Setup(service =>
                service.RerouteTripAsync(guidedTrip, cancellationToken))
                    .ReturnsAsync(reroutedTrip);

            // when
            Trip actualTrip =
                await this.tripCoordinationService.AdvanceTripByIdAsync(guidedTrip.Id, cancellationToken);

            // then
            actualTrip.Should().BeSameAs(reroutedTrip);

            this.tripGuidanceOrchestrationServiceMock.Verify(service =>
                service.GuideTripByIdAsync(guidedTrip.Id, cancellationToken),
                    Times.Once);

            this.tripPlanningOrchestrationServiceMock.Verify(service =>
                service.RerouteTripAsync(guidedTrip, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(RerouteExceptions))]
        public async Task ShouldKeepTripOffRouteOnAdvanceIfRerouteFailsAsync(Xeption rerouteException)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Trip guidedTrip = CreateRandomTrip();
            guidedTrip.Status = NavigationStatus.OffRoute;
            Trip reroutedTrip = CreateRandomTrip();

            this.tripGuidanceOrchestrationServiceMock.Setup(service =>
                service.GuideTripByIdAsync(guidedTrip.Id, cancellationToken))
                    .ReturnsAsync(guidedTrip);

            this.tripPlanningOrchestrationServiceMock.Setup(service =>
                service.RerouteTripAsync(guidedTrip, cancellationToken))
                    .ThrowsAsync(rerouteException);

            // when
            Trip actualTrip =
                await this.tripCoordinationService.AdvanceTripByIdAsync(guidedTrip.Id, cancellationToken);

            // then
            actualTrip.Should().BeSameAs(guidedTrip);

            this.tripGuidanceOrchestrationServiceMock.Verify(service =>
                service.GuideTripByIdAsync(guidedTrip.Id, cancellationToken),
                    Times.Once);

            this.tripPlanningOrchestrationServiceMock.Verify(service =>
                service.RerouteTripAsync(guidedTrip, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
