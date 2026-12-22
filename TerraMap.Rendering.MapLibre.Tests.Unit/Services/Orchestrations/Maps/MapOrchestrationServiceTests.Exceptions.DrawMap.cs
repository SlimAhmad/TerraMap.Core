// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using SkiaSharp;
using TerraMap.Rendering.MapLibre.Models.Services.Orchestrations.Maps.Exceptions;
using Xeptions;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Orchestrations.Maps
{
    public partial class MapOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnDrawMapIfCancellationRequestedAsync()
        {
            // given
            var someCanvas = new SKCanvas(new SKBitmap(width: 1, height: 1));
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask drawMapTask =
                this.mapOrchestrationService.DrawMapAsync(
                    someCanvas,
                    canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(drawMapTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task ShouldThrowDependencyValidationExceptionOnDrawMapIfValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            var someCanvas = new SKCanvas(new SKBitmap(width: 1, height: 1));

            this.surfaceServiceMock.Setup(service =>
                service.DrawFrameAsync(someCanvas, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyValidationException);

            var expectedMapOrchestrationDependencyValidationException =
                new MapOrchestrationDependencyValidationException(
                    message: "Map orchestration dependency validation error occurred, " +
                    "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            // when
            ValueTask drawMapTask =
                this.mapOrchestrationService.DrawMapAsync(
                    someCanvas,
                    TestContext.Current.CancellationToken);

            MapOrchestrationDependencyValidationException actualMapOrchestrationDependencyValidationException =
                await Assert.ThrowsAsync<MapOrchestrationDependencyValidationException>(
                    drawMapTask.AsTask);

            // then
            actualMapOrchestrationDependencyValidationException.Should().BeEquivalentTo(
                expectedMapOrchestrationDependencyValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationDependencyValidationException))),
                        Times.Once);

            this.surfaceServiceMock.Verify(service =>
                service.DrawFrameAsync(someCanvas, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnDrawMapIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            var someCanvas = new SKCanvas(new SKBitmap(width: 1, height: 1));

            this.surfaceServiceMock.Setup(service =>
                service.DrawFrameAsync(someCanvas, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            var expectedMapOrchestrationDependencyException =
                new MapOrchestrationDependencyException(
                    message: "Map orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            // when
            ValueTask drawMapTask =
                this.mapOrchestrationService.DrawMapAsync(
                    someCanvas,
                    TestContext.Current.CancellationToken);

            MapOrchestrationDependencyException actualMapOrchestrationDependencyException =
                await Assert.ThrowsAsync<MapOrchestrationDependencyException>(
                    drawMapTask.AsTask);

            // then
            actualMapOrchestrationDependencyException.Should().BeEquivalentTo(
                expectedMapOrchestrationDependencyException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationDependencyException))),
                        Times.Once);

            this.surfaceServiceMock.Verify(service =>
                service.DrawFrameAsync(someCanvas, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnDrawMapIfServiceErrorOccursAndLogItAsync()
        {
            // given
            var someCanvas = new SKCanvas(new SKBitmap(width: 1, height: 1));
            var serviceException = new Exception(GetRandomString());

            this.surfaceServiceMock.Setup(service =>
                service.DrawFrameAsync(someCanvas, It.IsAny<CancellationToken>()))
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
            ValueTask drawMapTask =
                this.mapOrchestrationService.DrawMapAsync(
                    someCanvas,
                    TestContext.Current.CancellationToken);

            MapOrchestrationServiceException actualMapOrchestrationServiceException =
                await Assert.ThrowsAsync<MapOrchestrationServiceException>(
                    drawMapTask.AsTask);

            // then
            actualMapOrchestrationServiceException.Should().BeEquivalentTo(
                expectedMapOrchestrationServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMapOrchestrationServiceException))),
                        Times.Once);

            this.surfaceServiceMock.Verify(service =>
                service.DrawFrameAsync(someCanvas, It.IsAny<CancellationToken>()),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
