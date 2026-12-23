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
        public async Task ShouldStopTripByIdAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Guid inputValue = Guid.NewGuid();
            Trip expectedTrip = CreateRandomTrip();

            this.tripPlanningOrchestrationServiceMock.Setup(service =>
                service.StopTripByIdAsync(inputValue, cancellationToken))
                    .ReturnsAsync(expectedTrip);

            // when
            Trip actualTrip =
                await this.tripCoordinationService.StopTripByIdAsync(inputValue, cancellationToken);

            // then
            actualTrip.Should().BeSameAs(expectedTrip);

            this.tripPlanningOrchestrationServiceMock.Verify(service =>
                service.StopTripByIdAsync(inputValue, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
