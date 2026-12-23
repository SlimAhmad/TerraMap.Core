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
        public async Task ShouldThrowValidationExceptionOnRemoveByIdIfValidationErrorOccursAsync(
            Xeption validationException)
        {
            // given
            Guid someOfflineRegionId = Guid.NewGuid();
            var innerException = validationException.InnerException as Xeption;

            var expectedOfflineRegionClientValidationException =
                new OfflineRegionClientValidationException(
                    message: "Offline region client validation error occurred, fix the errors and try again.",
                    innerException: innerException,
                    data: innerException.Data);

            this.offlineRegionOrchestrationServiceMock.Setup(service =>
                service.RemoveOfflineRegionByIdAsync(someOfflineRegionId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask<OfflineRegion> removeOfflineRegionByIdTask =
                this.offlineRegionClient.RemoveOfflineRegionByIdAsync(
                    someOfflineRegionId,
                    TestContext.Current.CancellationToken);

            OfflineRegionClientValidationException actualOfflineRegionClientValidationException =
                await Assert.ThrowsAsync<OfflineRegionClientValidationException>(
                    removeOfflineRegionByIdTask.AsTask);

            // then
            actualOfflineRegionClientValidationException.Should().BeEquivalentTo(
                expectedOfflineRegionClientValidationException);

            this.offlineRegionOrchestrationServiceMock.Verify(service =>
                service.RemoveOfflineRegionByIdAsync(someOfflineRegionId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.offlineRegionOrchestrationServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRemoveByIdIfDependencyErrorOccursAsync(
            Xeption dependencyException)
        {
            // given
            Guid someOfflineRegionId = Guid.NewGuid();
            var innerException = dependencyException.InnerException as Xeption;

            var expectedOfflineRegionClientDependencyException =
                new OfflineRegionClientDependencyException(
                    message: "Offline region client dependency error occurred, contact support.",
                    innerException: innerException,
                    data: innerException.Data);

            this.offlineRegionOrchestrationServiceMock.Setup(service =>
                service.RemoveOfflineRegionByIdAsync(someOfflineRegionId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<OfflineRegion> removeOfflineRegionByIdTask =
                this.offlineRegionClient.RemoveOfflineRegionByIdAsync(
                    someOfflineRegionId,
                    TestContext.Current.CancellationToken);

            OfflineRegionClientDependencyException actualOfflineRegionClientDependencyException =
                await Assert.ThrowsAsync<OfflineRegionClientDependencyException>(
                    removeOfflineRegionByIdTask.AsTask);

            // then
            actualOfflineRegionClientDependencyException.Should().BeEquivalentTo(
                expectedOfflineRegionClientDependencyException);

            this.offlineRegionOrchestrationServiceMock.Verify(service =>
                service.RemoveOfflineRegionByIdAsync(someOfflineRegionId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.offlineRegionOrchestrationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRemoveByIdIfServiceErrorOccursAsync()
        {
            // given
            Guid someOfflineRegionId = Guid.NewGuid();
            var serviceException = new Exception(GetRandomString());
            var innerException = new Xeption(serviceException.Message, serviceException);

            var expectedOfflineRegionClientServiceException =
                new OfflineRegionClientServiceException(
                    message: "Offline region client service error occurred, contact support.",
                    innerException: innerException,
                    data: serviceException.Data);

            this.offlineRegionOrchestrationServiceMock.Setup(service =>
                service.RemoveOfflineRegionByIdAsync(someOfflineRegionId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<OfflineRegion> removeOfflineRegionByIdTask =
                this.offlineRegionClient.RemoveOfflineRegionByIdAsync(
                    someOfflineRegionId,
                    TestContext.Current.CancellationToken);

            OfflineRegionClientServiceException actualOfflineRegionClientServiceException =
                await Assert.ThrowsAsync<OfflineRegionClientServiceException>(
                    removeOfflineRegionByIdTask.AsTask);

            // then
            actualOfflineRegionClientServiceException.Should().BeEquivalentTo(
                expectedOfflineRegionClientServiceException);

            this.offlineRegionOrchestrationServiceMock.Verify(service =>
                service.RemoveOfflineRegionByIdAsync(someOfflineRegionId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.offlineRegionOrchestrationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawOnRemoveByIdAsync()
        {
            // given
            Guid someOfflineRegionId = Guid.NewGuid();
            var cancelledToken = new CancellationToken(canceled: true);
            var operationCanceledException = new OperationCanceledException(cancelledToken);

            this.offlineRegionOrchestrationServiceMock.Setup(service =>
                service.RemoveOfflineRegionByIdAsync(someOfflineRegionId, cancelledToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<OfflineRegion> removeOfflineRegionByIdTask =
                this.offlineRegionClient.RemoveOfflineRegionByIdAsync(someOfflineRegionId, cancelledToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    removeOfflineRegionByIdTask.AsTask);

            // then
            actualException.Should().BeSameAs(operationCanceledException);
        }
    }
}
