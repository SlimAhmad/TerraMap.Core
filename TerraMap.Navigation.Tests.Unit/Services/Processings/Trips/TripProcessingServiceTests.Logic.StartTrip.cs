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
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Models.Brokers.Geometries;
using TerraMap.Navigation.Models.Services.Foundations.Trips;

namespace TerraMap.Navigation.Tests.Unit.Services.Processings.Trips
{
    public partial class TripProcessingServiceTests
    {
        [Fact]
        public async Task ShouldStartTripAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            DateTimeOffset currentDate = DateTimeOffset.UtcNow;
            Trip inputTrip = CreateRandomTrip();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(currentDate);

            this.geometryBrokerMock.Setup(broker =>
                broker.GetLengthInMetersAsync(inputTrip.Route.Path))
                    .ReturnsAsync(2000);

            this.tripServiceMock.Setup(service =>
                service.AddTripAsync(inputTrip, cancellationToken))
                    .ReturnsAsync(inputTrip);

            // when
            Trip actualTrip =
                await this.tripProcessingService.StartTripAsync(inputTrip, cancellationToken);

            // then
            actualTrip.Id.Should().NotBeEmpty();
            actualTrip.StartedDate.Should().Be(currentDate);
            actualTrip.Status.Should().Be(NavigationStatus.OnRoute);
            actualTrip.CurrentStep.ManeuverType.Should().Be(RouteManeuverType.Depart);
            actualTrip.NextStep.ManeuverType.Should().Be(RouteManeuverType.Turn);
            actualTrip.DistanceToNextStepInMeters.Should().Be(1000);
            actualTrip.RemainingDistanceInMeters.Should().Be(2000);
            actualTrip.RemainingDuration.Should().Be(TimeSpan.FromSeconds(300));

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.geometryBrokerMock.Verify(broker =>
                broker.GetLengthInMetersAsync(inputTrip.Route.Path),
                    Times.Once);

            this.tripServiceMock.Verify(service =>
                service.AddTripAsync(inputTrip, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
