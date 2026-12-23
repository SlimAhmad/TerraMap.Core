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
        public async Task ShouldRerouteTripAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Trip inputTrip = CreateRandomTrip();
            inputTrip.OffRouteLocationCount = 2;
            inputTrip.TravelledDistanceInMeters = 600;
            Route inputRoute = CreateRandomTrip().Route;

            this.geometryBrokerMock.Setup(broker =>
                broker.GetLengthInMetersAsync(inputRoute.Path))
                    .ReturnsAsync(1500);

            this.tripServiceMock.Setup(service =>
                service.ModifyTripAsync(inputTrip, cancellationToken))
                    .ReturnsAsync(inputTrip);

            // when
            Trip actualTrip =
                await this.tripProcessingService.RerouteTripAsync(
                    inputTrip,
                    inputRoute,
                    cancellationToken);

            // then
            actualTrip.Status.Should().Be(NavigationStatus.Rerouted);
            actualTrip.Route.Should().BeSameAs(inputRoute);
            actualTrip.OffRouteLocationCount.Should().Be(0);
            actualTrip.TravelledDistanceInMeters.Should().Be(0);
            actualTrip.RemainingDistanceInMeters.Should().Be(1500);

            this.tripServiceMock.Verify(service =>
                service.ModifyTripAsync(inputTrip, cancellationToken),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
