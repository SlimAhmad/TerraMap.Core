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
using TerraMap.Providers.Mapbox.Services.Orchestrations.MapboxTrips;
using Tynamix.ObjectFiller;

namespace TerraMap.Providers.Mapbox.Tests.Unit
{
    public class MapboxNavigationProviderTests
    {
        private readonly Mock<IMapboxTripOrchestrationService> mapboxTripOrchestrationServiceMock;
        private readonly MapboxNavigationProvider mapboxNavigationProvider;

        public MapboxNavigationProviderTests()
        {
            this.mapboxTripOrchestrationServiceMock = new Mock<IMapboxTripOrchestrationService>();

            this.mapboxNavigationProvider =
                new MapboxNavigationProvider(this.mapboxTripOrchestrationServiceMock.Object);
        }

        [Fact]
        public async Task ShouldStartNavigationSessionAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            NavigationRequest inputNavigationRequest = new Filler<NavigationRequest>().Create();
            NavigationSession returnedValue = new Filler<NavigationSession>().WithDates().Create();
            NavigationSession expectedValue = returnedValue.DeepClone();

            this.mapboxTripOrchestrationServiceMock.Setup(service =>
                service.StartTripAsync(inputNavigationRequest, cancellationToken))
                    .ReturnsAsync(returnedValue);

            // when
            NavigationSession actualValue =
                await this.mapboxNavigationProvider.StartNavigationSessionAsync(
                    inputNavigationRequest,
                    cancellationToken);

            // then
            actualValue.Should().BeEquivalentTo(expectedValue);

            this.mapboxTripOrchestrationServiceMock.Verify(service =>
                service.StartTripAsync(inputNavigationRequest, cancellationToken),
                    Times.Once);

            this.mapboxTripOrchestrationServiceMock.VerifyNoOtherCalls();
        }
    }
}