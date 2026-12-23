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
        public async Task ShouldRetrieveTripByIdAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Guid inputValue = Guid.NewGuid();
            Trip expectedTrip = CreateRandomTrip();

            this.tripServiceMock.Setup(service =>
                service.RetrieveTripByIdAsync(inputValue, cancellationToken))
                    .ReturnsAsync(expectedTrip);

            // when
            Trip actualTrip =
                await this.tripProcessingService.RetrieveTripByIdAsync(inputValue, cancellationToken);

            // then
            actualTrip.Should().BeSameAs(expectedTrip);

            this.tripServiceMock.Verify(service =>
                service.RetrieveTripByIdAsync(inputValue, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
