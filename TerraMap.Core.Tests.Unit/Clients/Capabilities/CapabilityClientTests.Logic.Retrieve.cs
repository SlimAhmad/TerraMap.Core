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

namespace TerraMap.Core.Tests.Unit.Clients.Capabilities
{
    public partial class CapabilityClientTests
    {
        [Fact]
        public async Task ShouldRetrieveMapCapabilitiesAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            MapCapabilities randomMapCapabilities = CreateRandomMapCapabilities();
            MapCapabilities retrievedMapCapabilities = randomMapCapabilities;
            MapCapabilities expectedMapCapabilities = retrievedMapCapabilities.DeepClone();

            this.capabilityServiceMock.Setup(service =>
                service.RetrieveMapCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(retrievedMapCapabilities);

            // when
            MapCapabilities actualMapCapabilities =
                await this.capabilityClient.RetrieveMapCapabilitiesAsync(cancellationToken);

            // then
            actualMapCapabilities.Should().BeEquivalentTo(expectedMapCapabilities);

            this.capabilityServiceMock.Verify(service =>
                service.RetrieveMapCapabilitiesAsync(cancellationToken),
                    Times.Once);

            this.capabilityServiceMock.VerifyNoOtherCalls();
        }
    }
}
