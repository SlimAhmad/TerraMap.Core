// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Core.Models.Services.Foundations.Capabilities;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.Capabilities
{
    public partial class CapabilityServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveMapCapabilitiesAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            MapCapabilities randomMapCapabilities = CreateRandomMapCapabilities();
            MapCapabilities retrievedMapCapabilities = randomMapCapabilities;
            MapCapabilities expectedMapCapabilities = retrievedMapCapabilities.DeepClone();

            this.capabilityBrokerMock.Setup(broker =>
                broker.GetMapCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(retrievedMapCapabilities);

            // when
            MapCapabilities actualMapCapabilities =
                await this.capabilityService.RetrieveMapCapabilitiesAsync(cancellationToken);

            // then
            actualMapCapabilities.Should().BeEquivalentTo(expectedMapCapabilities);

            this.capabilityBrokerMock.Verify(broker =>
                broker.GetMapCapabilitiesAsync(cancellationToken),
                    Times.Once);

            this.capabilityBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
