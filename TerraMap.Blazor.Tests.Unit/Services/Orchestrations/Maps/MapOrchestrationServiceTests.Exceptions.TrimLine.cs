// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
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
        public async Task ShouldThrowOperationCanceledExceptionOnTrimLineIfCancellationRequestedAsync()
        {
            // given
            string someId = GetRandomString();
            string someMapFeatureId = GetRandomString();
            double someFraction = 0.5;
            TimeSpan someDuration = TimeSpan.FromSeconds(1);
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask trimLineTask =
                this.mapOrchestrationService.TrimLineAsync(
                    someId,
                    someMapFeatureId,
                    someFraction,
                    someDuration,
                    canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(trimLineTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task
            ShouldThrowDependencyValidationExceptionOnTrimLineIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            string someId = GetRandomString();
            string someMapFeatureId = GetRandomString();
            double someFraction = 0.5;
            TimeSpan someDuration = TimeSpan.FromSeconds(1);

            this.sceneServiceMock.Setup(service =>
                service.TrimLineAsync(
                    someId,
                    someMapFeatureId,
                    someFraction,
                    someDuration,
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            var expectedMapOrchestrationDependencyValidationException =
                new MapOrchestrationDependencyValidationException(
                    message: "Map orchestration dependency validation error occurred, " +
                    "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            // when
            ValueTask trimLineTask =
                this.mapOrchestrationService.TrimLineAsync(
                    someId,
                    someMapFeatureId,
                    someFraction,
                    someDuration,
                    TestContext.Current.CancellationToken);

            MapOrchestrationDependencyValidationException actualMapOrchestrationDependencyValidationException =
                await Assert.ThrowsAsync<MapOrchestrationDependencyValidationException>(
                    trimLineTask.AsTask);

            // then
            actualMapOrchestrationDependencyValidationException.Should().BeEquivalentTo(
                expectedMapOrchestrationDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationDependencyValidationException))),
                        Times.Once);

            this.sceneServiceMock.Verify(service =>
                service.TrimLineAsync(
                    someId,
                    someMapFeatureId,
                    someFraction,
                    someDuration,
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnTrimLineIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            string someId = GetRandomString();
            string someMapFeatureId = GetRandomString();
            double someFraction = 0.5;
            TimeSpan someDuration = TimeSpan.FromSeconds(1);

            this.sceneServiceMock.Setup(service =>
                service.TrimLineAsync(
                    someId,
                    someMapFeatureId,
                    someFraction,
                    someDuration,
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            var expectedMapOrchestrationDependencyException =
                new MapOrchestrationDependencyException(
                    message: "Map orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            // when
            ValueTask trimLineTask =
                this.mapOrchestrationService.TrimLineAsync(
                    someId,
                    someMapFeatureId,
                    someFraction,
                    someDuration,
                    TestContext.Current.CancellationToken);

            MapOrchestrationDependencyException actualMapOrchestrationDependencyException =
                await Assert.ThrowsAsync<MapOrchestrationDependencyException>(
                    trimLineTask.AsTask);

            // then
            actualMapOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedMapOrchestrationDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationDependencyException))),
                        Times.Once);

            this.sceneServiceMock.Verify(service =>
                service.TrimLineAsync(
                    someId,
                    someMapFeatureId,
                    someFraction,
                    someDuration,
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnTrimLineIfServiceErrorOccursAndLogItAsync()
        {
            // given
            string someId = GetRandomString();
            string someMapFeatureId = GetRandomString();
            double someFraction = 0.5;
            TimeSpan someDuration = TimeSpan.FromSeconds(1);
            var serviceException = new Exception(GetRandomString());

            this.sceneServiceMock.Setup(service =>
                service.TrimLineAsync(
                    someId,
                    someMapFeatureId,
                    someFraction,
                    someDuration,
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
            ValueTask trimLineTask =
                this.mapOrchestrationService.TrimLineAsync(
                    someId,
                    someMapFeatureId,
                    someFraction,
                    someDuration,
                    TestContext.Current.CancellationToken);

            MapOrchestrationServiceException actualMapOrchestrationServiceException =
                await Assert.ThrowsAsync<MapOrchestrationServiceException>(
                    trimLineTask.AsTask);

            // then
            actualMapOrchestrationServiceException.Should().BeEquivalentTo(
                expectedMapOrchestrationServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationServiceException))),
                        Times.Once);

            this.sceneServiceMock.Verify(service =>
                service.TrimLineAsync(
                    someId,
                    someMapFeatureId,
                    someFraction,
                    someDuration,
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
