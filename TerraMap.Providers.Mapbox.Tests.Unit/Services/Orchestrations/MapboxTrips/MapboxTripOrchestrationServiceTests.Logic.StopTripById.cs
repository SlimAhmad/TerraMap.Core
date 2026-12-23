// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.NavigationSessions;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Orchestrations.MapboxTrips
{
    public partial class MapboxTripOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldStopTripByIdAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            Guid inputTripId = Guid.NewGuid();
            NavigationSession returnedNavigationSession = CreateNavigationSession();
            NavigationSession expectedNavigationSession = returnedNavigationSession.DeepClone();

            this.mapboxTripServiceMock.Setup(service =>
                service.StopTripByIdAsync(inputTripId, cancellationToken))
                    .ReturnsAsync(returnedNavigationSession);

            // when
            NavigationSession actualNavigationSession =
                await this.mapboxTripOrchestrationService.StopTripByIdAsync(
                    inputTripId,
                    cancellationToken);

            // then
            actualNavigationSession.Should().BeEquivalentTo(expectedNavigationSession);

            this.mapboxTripServiceMock.Verify(service =>
                service.StopTripByIdAsync(inputTripId, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
