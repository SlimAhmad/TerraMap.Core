// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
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
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfDependencyErrorOccursAsync(
            Xeption dependencyException)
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

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAsync()
        {
            // given
            var serviceException = new Exception(GetRandomString());
            var innerException = new Xeption(serviceException.Message, serviceException);

            var expectedCapabilityClientServiceException =
                new CapabilityClientServiceException(
                    message: "Capability client service error occurred, contact support.",
                    innerException: innerException,
                    data: serviceException.Data);

            this.capabilityServiceMock.Setup(service =>
                service.RetrieveMapCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<MapCapabilities> retrieveMapCapabilitiesTask =
                this.capabilityClient.RetrieveMapCapabilitiesAsync(
                    TestContext.Current.CancellationToken);

            CapabilityClientServiceException actualCapabilityClientServiceException =
                await Assert.ThrowsAsync<CapabilityClientServiceException>(
                    retrieveMapCapabilitiesTask.AsTask);

            // then
            actualCapabilityClientServiceException.Should().BeEquivalentTo(
                expectedCapabilityClientServiceException);

            this.capabilityServiceMock.Verify(service =>
                service.RetrieveMapCapabilitiesAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.capabilityServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            var cancelledToken = new CancellationToken(canceled: true);
            var operationCanceledException = new OperationCanceledException(cancelledToken);

            this.capabilityServiceMock.Setup(service =>
                service.RetrieveMapCapabilitiesAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<MapCapabilities> retrieveMapCapabilitiesTask =
                this.capabilityClient.RetrieveMapCapabilitiesAsync(cancelledToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveMapCapabilitiesTask.AsTask);

            // then
            actualException.Should().BeSameAs(operationCanceledException);

            this.capabilityServiceMock.Verify(service =>
                service.RetrieveMapCapabilitiesAsync(cancelledToken),
                    Times.Once);

            this.capabilityServiceMock.VerifyNoOtherCalls();
        }
    }
}
