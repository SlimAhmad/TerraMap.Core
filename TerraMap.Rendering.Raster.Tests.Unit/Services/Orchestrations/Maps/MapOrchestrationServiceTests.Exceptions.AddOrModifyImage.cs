// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Rendering.Raster.Models.Services.Orchestrations.Maps.Exceptions;
using Xeptions;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnAddOrModifyImageIfCancellationRequestedAsync()
        {
            // given
            var someMapImage = new MapImage();
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask addOrModifyImageTask =
                this.mapOrchestrationService.AddOrModifyImageAsync(
                    someMapImage,
                    canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(addOrModifyImageTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task
            ShouldThrowDependencyValidationExceptionOnAddOrModifyImageIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            var someMapImage = new MapImage();

            this.surfaceServiceMock.Setup(service =>
                service.AddOrModifyImageAsync(someMapImage, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            var expectedMapOrchestrationDependencyValidationException =
                new MapOrchestrationDependencyValidationException(
                    message: "Map orchestration dependency validation error occurred, " +
                    "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            // when
            ValueTask addOrModifyImageTask =
                this.mapOrchestrationService.AddOrModifyImageAsync(
                    someMapImage,
                    TestContext.Current.CancellationToken);

            MapOrchestrationDependencyValidationException actualMapOrchestrationDependencyValidationException =
                await Assert.ThrowsAsync<MapOrchestrationDependencyValidationException>(
                    addOrModifyImageTask.AsTask);

            // then
            actualMapOrchestrationDependencyValidationException.Should().BeEquivalentTo(
                expectedMapOrchestrationDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationDependencyValidationException))),
                        Times.Once);

            this.surfaceServiceMock.Verify(service =>
                service.AddOrModifyImageAsync(someMapImage, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnAddOrModifyImageIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            var someMapImage = new MapImage();

            this.surfaceServiceMock.Setup(service =>
                service.AddOrModifyImageAsync(someMapImage, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            var expectedMapOrchestrationDependencyException =
                new MapOrchestrationDependencyException(
                    message: "Map orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            // when
            ValueTask addOrModifyImageTask =
                this.mapOrchestrationService.AddOrModifyImageAsync(
                    someMapImage,
                    TestContext.Current.CancellationToken);

            MapOrchestrationDependencyException actualMapOrchestrationDependencyException =
                await Assert.ThrowsAsync<MapOrchestrationDependencyException>(
                    addOrModifyImageTask.AsTask);

            // then
            actualMapOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedMapOrchestrationDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationDependencyException))),
                        Times.Once);

            this.surfaceServiceMock.Verify(service =>
                service.AddOrModifyImageAsync(someMapImage, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnAddOrModifyImageIfServiceErrorOccursAndLogItAsync(
            )
        {
            // given
            var someMapImage = new MapImage();
            var serviceException = new Exception(GetRandomString());

            this.surfaceServiceMock.Setup(service =>
                service.AddOrModifyImageAsync(someMapImage, It.IsAny<CancellationToken>()))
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
            ValueTask addOrModifyImageTask =
                this.mapOrchestrationService.AddOrModifyImageAsync(
                    someMapImage,
                    TestContext.Current.CancellationToken);

            MapOrchestrationServiceException actualMapOrchestrationServiceException =
                await Assert.ThrowsAsync<MapOrchestrationServiceException>(
                    addOrModifyImageTask.AsTask);

            // then
            actualMapOrchestrationServiceException.Should().BeEquivalentTo(
                expectedMapOrchestrationServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationServiceException))),
                        Times.Once);

            this.surfaceServiceMock.Verify(service =>
                service.AddOrModifyImageAsync(someMapImage, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
