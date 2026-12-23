// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.NavigationSessions;
using Tynamix.ObjectFiller;

namespace TerraMap.Providers.Mapbox.Tests.Unit.Services.Orchestrations.MapboxTrips
{
    public partial class MapboxTripOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldStartTripAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            NavigationRequest inputNavigationRequest = new Filler<NavigationRequest>().Create();
            NavigationSession returnedNavigationSession = CreateNavigationSession();
            NavigationSession expectedNavigationSession = returnedNavigationSession.DeepClone();

            this.mapboxTripServiceMock.Setup(service =>
                service.StartTripAsync(inputNavigationRequest, cancellationToken))
                    .ReturnsAsync(returnedNavigationSession);

            // when
            NavigationSession actualNavigationSession =
                await this.mapboxTripOrchestrationService.StartTripAsync(
                    inputNavigationRequest,
                    cancellationToken);

            // then
            actualNavigationSession.Should().BeEquivalentTo(expectedNavigationSession);

            this.mapboxTripServiceMock.Verify(service =>
                service.StartTripAsync(inputNavigationRequest, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        private static NavigationSession CreateNavigationSession() =>
            new Filler<NavigationSession>().WithDates().Create();
    }
}
