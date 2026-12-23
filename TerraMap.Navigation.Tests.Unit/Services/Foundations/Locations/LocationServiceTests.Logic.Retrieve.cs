// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Locations;

namespace TerraMap.Navigation.Tests.Unit.Services.Foundations.Locations
{
    public partial class LocationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveLocationAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            LocationRequest inputLocationRequest = CreateRandomLocationRequest();
            Location randomLocation = CreateRandomLocation();
            Location retrievedLocation = randomLocation;
            Location expectedLocation = retrievedLocation.DeepClone();
            SetupCapabilities(CreateLocationCapabilities());

            this.locationBrokerMock.Setup(broker =>
                broker.GetLocationAsync(inputLocationRequest, cancellationToken))
                    .ReturnsAsync(retrievedLocation);

            // when
            Location actualLocation =
                await this.locationService.RetrieveLocationAsync(inputLocationRequest, cancellationToken);

            // then
            actualLocation.Should().BeEquivalentTo(expectedLocation);
            VerifyCapabilitiesCall();

            this.locationBrokerMock.Verify(broker =>
                broker.GetLocationAsync(inputLocationRequest, cancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
