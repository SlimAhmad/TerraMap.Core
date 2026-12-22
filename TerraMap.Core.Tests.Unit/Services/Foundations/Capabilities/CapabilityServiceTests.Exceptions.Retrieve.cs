// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Core.Models.Services.Foundations.Capabilities;
using TerraMap.Core.Models.Services.Foundations.Capabilities.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.Capabilities
{
    public partial class CapabilityServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync()
        {
            // given
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutCapabilityException =
                new TimeoutCapabilityException(
                    message: "Failed capability timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedCapabilityDependencyException =
                new CapabilityDependencyException(
                    message: "Capability dependency error occurred, contact support.",
                    innerException: timeoutCapabilityException);

            this.capabilityBrokerMock.Setup(broker =>
                broker.GetMapCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<MapCapabilities> retrieveMapCapabilitiesTask =
                this.capabilityService.RetrieveMapCapabilitiesAsync(
                    TestContext.Current.CancellationToken);

            CapabilityDependencyException actualCapabilityDependencyException =
                await Assert.ThrowsAsync<CapabilityDependencyException>(
                    retrieveMapCapabilitiesTask.AsTask);

            // then
            actualCapabilityDependencyException.Should().BeEquivalentTo(
                expectedCapabilityDependencyException);

            this.capabilityBrokerMock.Verify(broker =>
                broker.GetMapCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedCapabilityDependencyException))),
                        Times.Once);

            this.capabilityBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<MapCapabilities> retrieveMapCapabilitiesTask =
                this.capabilityService.RetrieveMapCapabilitiesAsync(cancelledToken);

            // then
            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveMapCapabilitiesTask.AsTask);

            actualException.CancellationToken.Should().Be(cancelledToken);
            this.capabilityBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            var serviceException = new Exception(GetRandomString());

            var failedCapabilityServiceException =
                new FailedCapabilityServiceException(
                    message: "Failed capability service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedCapabilityServiceException =
                new CapabilityServiceException(
                    message: "Capability service error occurred, contact support.",
                    innerException: failedCapabilityServiceException);

            this.capabilityBrokerMock.Setup(broker =>
                broker.GetMapCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<MapCapabilities> retrieveMapCapabilitiesTask =
                this.capabilityService.RetrieveMapCapabilitiesAsync(
                    TestContext.Current.CancellationToken);

            CapabilityServiceException actualCapabilityServiceException =
                await Assert.ThrowsAsync<CapabilityServiceException>(
                    retrieveMapCapabilitiesTask.AsTask);

            // then
            actualCapabilityServiceException.Should().BeEquivalentTo(
                expectedCapabilityServiceException);

            this.capabilityBrokerMock.Verify(broker =>
                broker.GetMapCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedCapabilityServiceException))),
                        Times.Once);

            this.capabilityBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
