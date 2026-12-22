// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Core.Models.Clients.Capabilities.Exceptions;
using TerraMap.Core.Models.Services.Foundations.Capabilities;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.Capabilities
{
    public partial class CapabilityClientTests
    {
        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfDependencyErrorOccursAsync(Xeption dependencyException)
        {
            // given
            var innerException = dependencyException.InnerException as Xeption;

            var expectedCapabilityClientDependencyException =
                new CapabilityClientDependencyException(
                    message: "Capability client dependency error occurred, contact support.",
                    innerException: innerException,
                    data: innerException.Data);

            this.capabilityServiceMock.Setup(service =>
                service.RetrieveMapCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<MapCapabilities> retrieveMapCapabilitiesTask =
                this.capabilityClient.RetrieveMapCapabilitiesAsync(
                    TestContext.Current.CancellationToken);

            CapabilityClientDependencyException actualCapabilityClientDependencyException =
                await Assert.ThrowsAsync<CapabilityClientDependencyException>(
                    retrieveMapCapabilitiesTask.AsTask);

            // then
            actualCapabilityClientDependencyException.Should().BeEquivalentTo(
                expectedCapabilityClientDependencyException);

            this.capabilityServiceMock.Verify(service =>
                service.RetrieveMapCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.capabilityServiceMock.VerifyNoOtherCalls();
        }
    }
}
