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
using TerraMap.Blazor.Models.Services.Orchestrations.Maps.Exceptions;
using Xeptions;

namespace TerraMap.Blazor.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRemoveFeaturesByIdsIfCancellationRequestedAsync()
        {
            // given
            string someId = GetRandomString();
            List<string> someMapFeatureIds = [GetRandomString()];
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask removeFeaturesByIdsTask =
                this.mapOrchestrationService.RemoveFeaturesByIdsAsync(
                    someId,
                    someMapFeatureIds,
                    canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(removeFeaturesByIdsTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task
            ShouldThrowDependencyValidationExceptionOnRemoveFeaturesByIdsIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            string someId = GetRandomString();
            List<string> someMapFeatureIds = [GetRandomString()];

            this.sceneServiceMock.Setup(service =>
                service.RemoveFeaturesByIdsAsync(
                    someId,
                    someMapFeatureIds,
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            var expectedMapOrchestrationDependencyValidationException =
                new MapOrchestrationDependencyValidationException(
                    message: "Map orchestration dependency validation error occurred, " +
                    "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            // when
            ValueTask removeFeaturesByIdsTask =
                this.mapOrchestrationService.RemoveFeaturesByIdsAsync(
                    someId,
                    someMapFeatureIds,
                    TestContext.Current.CancellationToken);

            MapOrchestrationDependencyValidationException actualMapOrchestrationDependencyValidationException =
                await Assert.ThrowsAsync<MapOrchestrationDependencyValidationException>(
                    removeFeaturesByIdsTask.AsTask);

            // then
            actualMapOrchestrationDependencyValidationException.Should().BeEquivalentTo(
                expectedMapOrchestrationDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationDependencyValidationException))),
                        Times.Once);

            this.sceneServiceMock.Verify(service =>
                service.RemoveFeaturesByIdsAsync(
                    someId,
                    someMapFeatureIds,
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRemoveFeaturesByIdsIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            string someId = GetRandomString();
            List<string> someMapFeatureIds = [GetRandomString()];

            this.sceneServiceMock.Setup(service =>
                service.RemoveFeaturesByIdsAsync(
                    someId,
                    someMapFeatureIds,
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            var expectedMapOrchestrationDependencyException =
                new MapOrchestrationDependencyException(
                    message: "Map orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            // when
            ValueTask removeFeaturesByIdsTask =
                this.mapOrchestrationService.RemoveFeaturesByIdsAsync(
                    someId,
                    someMapFeatureIds,
                    TestContext.Current.CancellationToken);

            MapOrchestrationDependencyException actualMapOrchestrationDependencyException =
                await Assert.ThrowsAsync<MapOrchestrationDependencyException>(
                    removeFeaturesByIdsTask.AsTask);

            // then
            actualMapOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedMapOrchestrationDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationDependencyException))),
                        Times.Once);

            this.sceneServiceMock.Verify(service =>
                service.RemoveFeaturesByIdsAsync(
                    someId,
                    someMapFeatureIds,
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRemoveFeaturesByIdsIfServiceErrorOccursAndLogItAsync()
        {
            // given
            string someId = GetRandomString();
            List<string> someMapFeatureIds = [GetRandomString()];
            var serviceException = new Exception(GetRandomString());

            this.sceneServiceMock.Setup(service =>
                service.RemoveFeaturesByIdsAsync(
                    someId,
                    someMapFeatureIds,
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            var failedMapOrchestrationServiceException =
                new FailedMapOrchestrationServiceException(
                    message: "Failed map orchestration service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedMapOrchestrationServiceException =
                new MapOrchestrationServiceException(
                    message: "Map orchestration service error occurred, contact support.",
                    innerException: failedMapOrchestrationServiceException);

            // when
            ValueTask removeFeaturesByIdsTask =
                this.mapOrchestrationService.RemoveFeaturesByIdsAsync(
                    someId,
                    someMapFeatureIds,
                    TestContext.Current.CancellationToken);

            MapOrchestrationServiceException actualMapOrchestrationServiceException =
                await Assert.ThrowsAsync<MapOrchestrationServiceException>(
                    removeFeaturesByIdsTask.AsTask);

            // then
            actualMapOrchestrationServiceException.Should().BeEquivalentTo(
                expectedMapOrchestrationServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationServiceException))),
                        Times.Once);

            this.sceneServiceMock.Verify(service =>
                service.RemoveFeaturesByIdsAsync(
                    someId,
                    someMapFeatureIds,
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
