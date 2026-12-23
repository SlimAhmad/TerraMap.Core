// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.OfflineRegions;
using TerraMap.Core.Models.Clients.OfflineRegions.Exceptions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Clients.OfflineRegions
{
    public partial class OfflineRegionClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowValidationExceptionOnRetrieveAllIfValidationErrorOccursAsync(
            Xeption validationException)
        {
            // given
            var innerException = validationException.InnerException as Xeption;

            var expectedOfflineRegionClientValidationException =
                new OfflineRegionClientValidationException(
                    message: "Offline region client validation error occurred, fix the errors and try again.",
                    innerException: innerException,
                    data: innerException.Data);

            this.offlineRegionOrchestrationServiceMock.Setup(service =>
                service.RetrieveAllOfflineRegionsAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask<List<OfflineRegion>> retrieveAllOfflineRegionsTask =
                this.offlineRegionClient.RetrieveAllOfflineRegionsAsync(
                    TestContext.Current.CancellationToken);

            OfflineRegionClientValidationException actualOfflineRegionClientValidationException =
                await Assert.ThrowsAsync<OfflineRegionClientValidationException>(
                    retrieveAllOfflineRegionsTask.AsTask);

            // then
            actualOfflineRegionClientValidationException.Should().BeEquivalentTo(
                expectedOfflineRegionClientValidationException);

            this.offlineRegionOrchestrationServiceMock.Verify(service =>
                service.RetrieveAllOfflineRegionsAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.offlineRegionOrchestrationServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveAllIfDependencyErrorOccursAsync(
            Xeption dependencyException)
        {
            // given
            var innerException = dependencyException.InnerException as Xeption;

            var expectedOfflineRegionClientDependencyException =
                new OfflineRegionClientDependencyException(
                    message: "Offline region client dependency error occurred, contact support.",
                    innerException: innerException,
                    data: innerException.Data);

            this.offlineRegionOrchestrationServiceMock.Setup(service =>
                service.RetrieveAllOfflineRegionsAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<OfflineRegion>> retrieveAllOfflineRegionsTask =
                this.offlineRegionClient.RetrieveAllOfflineRegionsAsync(
                    TestContext.Current.CancellationToken);

            OfflineRegionClientDependencyException actualOfflineRegionClientDependencyException =
                await Assert.ThrowsAsync<OfflineRegionClientDependencyException>(
                    retrieveAllOfflineRegionsTask.AsTask);

            // then
            actualOfflineRegionClientDependencyException.Should().BeEquivalentTo(
                expectedOfflineRegionClientDependencyException);

            this.offlineRegionOrchestrationServiceMock.Verify(service =>
                service.RetrieveAllOfflineRegionsAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.offlineRegionOrchestrationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveAllIfServiceErrorOccursAsync()
        {
            // given
            var serviceException = new Exception(GetRandomString());
            var innerException = new Xeption(serviceException.Message, serviceException);

            var expectedOfflineRegionClientServiceException =
                new OfflineRegionClientServiceException(
                    message: "Offline region client service error occurred, contact support.",
                    innerException: innerException,
                    data: serviceException.Data);

            this.offlineRegionOrchestrationServiceMock.Setup(service =>
                service.RetrieveAllOfflineRegionsAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<OfflineRegion>> retrieveAllOfflineRegionsTask =
                this.offlineRegionClient.RetrieveAllOfflineRegionsAsync(
                    TestContext.Current.CancellationToken);

            OfflineRegionClientServiceException actualOfflineRegionClientServiceException =
                await Assert.ThrowsAsync<OfflineRegionClientServiceException>(
                    retrieveAllOfflineRegionsTask.AsTask);

            // then
            actualOfflineRegionClientServiceException.Should().BeEquivalentTo(
                expectedOfflineRegionClientServiceException);

            this.offlineRegionOrchestrationServiceMock.Verify(service =>
                service.RetrieveAllOfflineRegionsAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.offlineRegionOrchestrationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawOnRetrieveAllAsync()
        {
            // given
            var cancelledToken = new CancellationToken(canceled: true);
            var operationCanceledException = new OperationCanceledException(cancelledToken);

            this.offlineRegionOrchestrationServiceMock.Setup(service =>
                service.RetrieveAllOfflineRegionsAsync(cancelledToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<OfflineRegion>> retrieveAllOfflineRegionsTask =
                this.offlineRegionClient.RetrieveAllOfflineRegionsAsync(cancelledToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveAllOfflineRegionsTask.AsTask);

            // then
            actualException.Should().BeSameAs(operationCanceledException);
        }
    }
}
