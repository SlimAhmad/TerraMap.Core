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
using TerraMap.Abstractions.Annotations;

namespace TerraMap.Markers.Tests.Unit.Clients.Markers
{
    public partial class MarkerClientTests
    {
        [Fact]
        public async Task ShouldAddOrModifyMarkersAsync()
        {
            // given
            List<MarkerAnnotation> inputMarkers = CreateRandomMarkers();
            SetupHasMovingMarkers(hasMovingMarkers: false);

            // when
            await this.markerClient.AddOrModifyMarkersAsync(inputMarkers, TestContext.Current.CancellationToken);

            // then
            this.markerOrchestrationServiceMock.Verify(service =>
                service.AddOrModifyMarkersAsync(inputMarkers, TestContext.Current.CancellationToken),
                    Times.Once);

            await this.markerClient.DisposeAsync();
            this.markerOrchestrationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRefreshMarkersUntilTheyHaveArrivedAsync()
        {
            // given
            var arrivedSource = new TaskCompletionSource();
            int refreshCount = 0;
            SetupHasMovingMarkers(hasMovingMarkers: true);

            this.markerOrchestrationServiceMock.Setup(service =>
                service.RefreshMarkersAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(() => CreateMarkerFrame(isMoving: ++refreshCount < 3))
                    .Callback(() => _ = refreshCount == 2 && arrivedSource.TrySetResult());

            // when
            await this.markerClient.AddOrModifyMarkersAsync(
                CreateRandomMarkers(),
                TestContext.Current.CancellationToken);

            await this.markerClient.AddOrModifyMarkersAsync(
                CreateRandomMarkers(),
                TestContext.Current.CancellationToken);

            // then
            await arrivedSource.Task.WaitAsync(timeout, TestContext.Current.CancellationToken);
            await Task.Delay(millisecondsDelay: 100, TestContext.Current.CancellationToken);
            refreshCount.Should().Be(3);
            await this.markerClient.DisposeAsync();
        }

        [Fact]
        public async Task ShouldMoveMarkersAgainAfterRefreshFailsAsync()
        {
            // given
            var failedSource = new TaskCompletionSource();
            var refreshedSource = new TaskCompletionSource();
            SetupHasMovingMarkers(hasMovingMarkers: true);

            this.markerOrchestrationServiceMock.Setup(service =>
                service.RefreshMarkersAsync(It.IsAny<CancellationToken>()))
                    .Callback(() => failedSource.TrySetResult())
                    .ThrowsAsync(new Exception(GetRandomString()));

            await this.markerClient.AddOrModifyMarkersAsync(
                CreateRandomMarkers(),
                TestContext.Current.CancellationToken);

            await failedSource.Task.WaitAsync(timeout, TestContext.Current.CancellationToken);

            this.markerOrchestrationServiceMock.Setup(service =>
                service.RefreshMarkersAsync(It.IsAny<CancellationToken>()))
                    .Callback(() => refreshedSource.TrySetResult())
                    .ReturnsAsync(CreateMarkerFrame(isMoving: false));

            // when
            await this.markerClient.AddOrModifyMarkersAsync(
                CreateRandomMarkers(),
                TestContext.Current.CancellationToken);

            // then
            await refreshedSource.Task.WaitAsync(timeout, TestContext.Current.CancellationToken);
            await this.markerClient.DisposeAsync();
        }

        [Fact]
        public async Task ShouldStopMovingMarkersWhenDisposedAsync()
        {
            // given
            int refreshCount = 0;
            SetupHasMovingMarkers(hasMovingMarkers: true);

            this.markerOrchestrationServiceMock.Setup(service =>
                service.RefreshMarkersAsync(It.IsAny<CancellationToken>()))
                    .Callback(() => refreshCount++)
                    .ReturnsAsync(CreateMarkerFrame(isMoving: true));

            await this.markerClient.AddOrModifyMarkersAsync(
                CreateRandomMarkers(),
                TestContext.Current.CancellationToken);

            // when
            await this.markerClient.DisposeAsync();

            // then
            int expectedRefreshCount = refreshCount;
            await Task.Delay(millisecondsDelay: 100, TestContext.Current.CancellationToken);
            refreshCount.Should().Be(expectedRefreshCount);
        }
    }
}
