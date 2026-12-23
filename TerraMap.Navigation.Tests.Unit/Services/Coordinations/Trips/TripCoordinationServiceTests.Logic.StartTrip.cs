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

namespace TerraMap.Navigation.Tests.Unit.Services.Coordinations.Trips
{
    public partial class TripCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldStartTripAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Trip inputTrip = CreateRandomTrip();
            Location currentLocation = CreateRandomTrip().Location;
            Trip startedTrip = CreateRandomTrip();

            this.tripGuidanceOrchestrationServiceMock.Setup(service =>
                service.RetrieveLocationAsync(It.IsAny<LocationRequest>(), cancellationToken))
                    .ReturnsAsync(currentLocation);

            this.tripPlanningOrchestrationServiceMock.Setup(service =>
                service.StartTripAsync(inputTrip, cancellationToken))
                    .ReturnsAsync(startedTrip);

            // when
            Trip actualTrip =
                await this.tripCoordinationService.StartTripAsync(inputTrip, cancellationToken);

            // then
            actualTrip.Should().BeSameAs(startedTrip);
            inputTrip.Location.Should().BeSameAs(currentLocation);

            this.tripGuidanceOrchestrationServiceMock.Verify(service =>
                service.RetrieveLocationAsync(It.IsAny<LocationRequest>(), cancellationToken),
                    Times.Once);

            this.tripPlanningOrchestrationServiceMock.Verify(service =>
                service.StartTripAsync(inputTrip, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
