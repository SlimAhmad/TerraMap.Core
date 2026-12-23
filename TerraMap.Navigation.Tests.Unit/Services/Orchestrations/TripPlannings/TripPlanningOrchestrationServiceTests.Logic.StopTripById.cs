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
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Models.Services.Foundations.Trips;

namespace TerraMap.Navigation.Tests.Unit.Services.Orchestrations.TripPlannings
{
    public partial class TripPlanningOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldStopTripByIdAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Guid inputValue = Guid.NewGuid();
            Trip expectedTrip = CreateRandomTrip();

            this.tripProcessingServiceMock.Setup(service =>
                service.StopTripByIdAsync(inputValue, cancellationToken))
                    .ReturnsAsync(expectedTrip);

            // when
            Trip actualTrip =
                await this.tripPlanningOrchestrationService.StopTripByIdAsync(inputValue, cancellationToken);

            // then
            actualTrip.Should().BeSameAs(expectedTrip);

            this.tripProcessingServiceMock.Verify(service =>
                service.StopTripByIdAsync(inputValue, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
