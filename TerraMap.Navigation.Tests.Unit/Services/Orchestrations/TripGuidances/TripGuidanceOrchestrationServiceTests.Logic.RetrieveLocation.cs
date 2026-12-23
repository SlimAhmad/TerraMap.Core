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
using TerraMap.Abstractions.VoiceInstructions;
using TerraMap.Navigation.Models.Services.Foundations.Trips;

namespace TerraMap.Navigation.Tests.Unit.Services.Orchestrations.TripGuidances
{
    public partial class TripGuidanceOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveLocationAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            var inputLocationRequest = new LocationRequest();
            Location expectedLocation = CreateRandomTrip().Location;

            this.locationProcessingServiceMock.Setup(service =>
                service.RetrieveLocationAsync(inputLocationRequest, cancellationToken))
                    .ReturnsAsync(expectedLocation);

            // when
            Location actualLocation =
                await this.tripGuidanceOrchestrationService.RetrieveLocationAsync(
                    inputLocationRequest,
                    cancellationToken);

            // then
            actualLocation.Should().BeSameAs(expectedLocation);

            this.locationProcessingServiceMock.Verify(service =>
                service.RetrieveLocationAsync(inputLocationRequest, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
