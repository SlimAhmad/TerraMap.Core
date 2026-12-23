// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Markers.Models.Cameras;

namespace TerraMap.Markers.Tests.Unit.Clients.Markers
{
    public partial class MarkerClientTests
    {
        [Fact]
        public async Task ShouldFollowMarkerUntilUserMovesMapAsync()
        {
            // given
            Action gestureHandler = null;
            int stopCount = 0;
            var stoppedSource = new TaskCompletionSource();
            var inputMarkerCamera = new MarkerCamera();

            this.markerClient.FollowingStopped += (_, _) =>
            {
                stopCount++;
                stoppedSource.TrySetResult();
            };

            this.markerOrchestrationServiceMock.Setup(service =>
                service.FollowMarkerAsync(
                    inputMarkerCamera,
                    It.IsAny<Action>(),
                    TestContext.Current.CancellationToken))
                        .Callback((MarkerCamera _, Action handler, CancellationToken _) => gestureHandler = handler);

            // when
            await this.markerClient.FollowMarkerAsync(inputMarkerCamera, TestContext.Current.CancellationToken);
            gestureHandler?.Invoke();
            gestureHandler?.Invoke();
            await stoppedSource.Task.WaitAsync(timeout, TestContext.Current.CancellationToken);
            await this.markerClient.DisposeAsync();

            // then
            stopCount.Should().Be(1);

            this.markerOrchestrationServiceMock.Verify(service =>
                service.FollowMarkerAsync(
                    inputMarkerCamera,
                    It.IsAny<Action>(),
                    TestContext.Current.CancellationToken),
                        Times.Once);

            this.markerOrchestrationServiceMock.Verify(service =>
                service.StopFollowingAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.markerOrchestrationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldStopFollowingWhenDisposedAsync()
        {
            // given
            var someMarkerCamera = new MarkerCamera();
            await this.markerClient.FollowMarkerAsync(someMarkerCamera, TestContext.Current.CancellationToken);

            this.markerOrchestrationServiceMock.Setup(service =>
                service.StopFollowingAsync(It.IsAny<CancellationToken>()))
                    .ThrowsAsync(new Exception(GetRandomString()));

            // when
            await this.markerClient.DisposeAsync();

            // then
            this.markerOrchestrationServiceMock.Verify(service =>
                service.StopFollowingAsync(It.IsAny<CancellationToken>()),
                    Times.Once);
        }
    }
}
