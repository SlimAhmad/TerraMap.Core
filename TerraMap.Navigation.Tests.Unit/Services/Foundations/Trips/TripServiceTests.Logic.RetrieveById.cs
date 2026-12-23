// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Models.Services.Foundations.Trips;

namespace TerraMap.Navigation.Tests.Unit.Services.Foundations.Trips
{
    public partial class TripServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveTripByIdAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Guid inputValue = Guid.NewGuid();
            Trip returnedTrip = CreateRandomTrip();
            Trip expectedTrip = returnedTrip.DeepClone();

            this.tripStorageBrokerMock.Setup(broker =>
                broker.SelectTripByIdAsync(inputValue, cancellationToken))
                    .ReturnsAsync(returnedTrip);

            // when
            Trip actualTrip =
                await this.tripService.RetrieveTripByIdAsync(inputValue, cancellationToken);

            // then
            actualTrip.Should().BeEquivalentTo(expectedTrip);

            this.tripStorageBrokerMock.Verify(broker =>
                broker.SelectTripByIdAsync(inputValue, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
