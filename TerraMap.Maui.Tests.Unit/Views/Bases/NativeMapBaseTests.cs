// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Graphics;
using Moq;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Abstractions.Renderers.Exceptions;
using TerraMap.Maui.Tests.Unit.Dispatchers;
using TerraMap.Maui.Views.Bases;

namespace TerraMap.Maui.Tests.Unit.Views.Bases
{
    public class NativeMapBaseTests
    {
        private readonly Mock<INativeMapRenderer> nativeMapRendererMock;

        public NativeMapBaseTests()
        {
            DispatcherProvider.SetCurrent(new ImmediateDispatcherProvider());
            this.nativeMapRendererMock = new Mock<INativeMapRenderer>();
        }

        [Fact]
        public void ShouldInitializeRendererOnceItIsOnTheScreen()
        {
            // given
            int readyCount = 0;
            var mapCamera = new MapCamera();
            var nativeMapBase = new NativeMapBase();
            nativeMapBase.InitialCamera = mapCamera;
            nativeMapBase.Renderer = this.nativeMapRendererMock.Object;
            nativeMapBase.Ready += (_, _) => readyCount++;
            nativeMapBase.Frame = new Rect(x: 0, y: 0, width: 400, height: 300);
            this.nativeMapRendererMock.VerifyNoOtherCalls();

            // when
            nativeMapBase.Handler = new Mock<IViewHandler>().Object;
            nativeMapBase.Frame = new Rect(x: 0, y: 0, width: 500, height: 300);

            // then
            readyCount.Should().Be(1);

            this.nativeMapRendererMock.Verify(renderer =>
                renderer.InitializeAsync(
                    It.Is<MapState>(mapState =>
                        mapState.Camera == mapCamera && mapState.Viewport.Width == 400),
                    It.IsAny<CancellationToken>()),
                        Times.Once);

            this.nativeMapRendererMock.Verify(renderer =>
                renderer.ResizeAsync(
                    It.Is<MapViewport>(mapViewport => mapViewport.Width == 500),
                    It.IsAny<CancellationToken>()),
                        Times.Once);

            this.nativeMapRendererMock.VerifyNoOtherCalls();
        }

        [Fact]
        public void ShouldReportFailureOfNativeRenderer()
        {
            // given
            var expectedException = new InvalidOperationException();
            var actualExceptions = new List<Exception>();
            var nativeMapBase = new NativeMapBase();
            nativeMapBase.Renderer = this.nativeMapRendererMock.Object;
            nativeMapBase.Failed += (_, eventArgs) => actualExceptions.Add(eventArgs.Exception);
            nativeMapBase.Frame = new Rect(x: 0, y: 0, width: 400, height: 300);

            this.nativeMapRendererMock.Setup(renderer =>
                renderer.InitializeAsync(It.IsAny<MapState>(), It.IsAny<CancellationToken>()))
                    .Returns(ValueTask.FromException(expectedException));

            // when
            nativeMapBase.Handler = new Mock<IViewHandler>().Object;

            // then
            actualExceptions.Should().ContainSingle().Which.Should().BeSameAs(expectedException);
        }

        [Fact]
        public void ShouldReportOnlyFailureOfStartIfSizeChanges()
        {
            // given
            var start = new TaskCompletionSource();
            var expectedException = new InvalidOperationException();
            var actualExceptions = new List<Exception>();
            var nativeMapBase = new NativeMapBase();
            nativeMapBase.Renderer = this.nativeMapRendererMock.Object;
            nativeMapBase.Frame = new Rect(x: 0, y: 0, width: 400, height: 300);
            nativeMapBase.Failed += (_, eventArgs) => actualExceptions.Add(eventArgs.Exception);

            this.nativeMapRendererMock.Setup(renderer =>
                renderer.InitializeAsync(It.IsAny<MapState>(), It.IsAny<CancellationToken>()))
                    .Returns(new ValueTask(start.Task));

            this.nativeMapRendererMock.Setup(renderer =>
                renderer.ResizeAsync(It.IsAny<MapViewport>(), It.IsAny<CancellationToken>()))
                    .Returns(ValueTask.FromException(new NotSupportedException()));

            // when
            nativeMapBase.Handler = new Mock<IViewHandler>().Object;
            nativeMapBase.Frame = new Rect(x: 0, y: 0, width: 500, height: 300);
            start.SetException(expectedException);
            nativeMapBase.Frame = new Rect(x: 0, y: 0, width: 600, height: 300);

            // then
            actualExceptions.Should().ContainSingle().Which.Should().BeSameAs(expectedException);
        }

        [Fact]
        public async Task ShouldStartAgainOnceConnectionReturnsAsync()
        {
            // given
            var connectionException = new ConnectionException();
            var actualExceptions = new List<Exception>();
            var ready = new TaskCompletionSource();
            var nativeMapBase = new NativeMapBase();
            nativeMapBase.Renderer = this.nativeMapRendererMock.Object;
            nativeMapBase.ReconnectInterval = TimeSpan.FromMilliseconds(1);
            nativeMapBase.Failed += (_, eventArgs) => actualExceptions.Add(eventArgs.Exception);
            nativeMapBase.Ready += (_, _) => ready.SetResult();

            this.nativeMapRendererMock.SetupSequence(renderer =>
                renderer.InitializeAsync(It.IsAny<MapState>(), It.IsAny<CancellationToken>()))
                    .Returns(ValueTask.FromException(connectionException))
                    .Returns(ValueTask.FromException(connectionException))
                    .Returns(ValueTask.CompletedTask);

            // when
            ShowPage(nativeMapBase);
            await ready.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);

            // then
            actualExceptions.Should().ContainSingle().Which.Should().BeSameAs(connectionException);

            this.nativeMapRendererMock.Verify(renderer =>
                renderer.InitializeAsync(It.IsAny<MapState>(), It.IsAny<CancellationToken>()),
                    Times.Exactly(3));
        }

        [Fact]
        public async Task ShouldStartAgainOnlyWhileItIsOnTheScreenAsync()
        {
            // given
            int startCount = 0;
            var nativeMapBase = new NativeMapBase();
            nativeMapBase.Renderer = this.nativeMapRendererMock.Object;
            nativeMapBase.ReconnectInterval = TimeSpan.FromMilliseconds(50);

            this.nativeMapRendererMock.Setup(renderer =>
                renderer.InitializeAsync(It.IsAny<MapState>(), It.IsAny<CancellationToken>()))
                    .Callback(() => startCount++)
                    .Returns(() => ValueTask.FromException(new ConnectionException()));

            // when
            ContentPage contentPage = ShowPage(nativeMapBase);
            contentPage.Content = null;
            await Task.Delay(millisecondsDelay: 300, TestContext.Current.CancellationToken);
            int startCountAfterLeaving = startCount;
            contentPage.Content = nativeMapBase;

            // then
            startCountAfterLeaving.Should().Be(1);
            startCount.Should().BeGreaterThan(1);
        }

        [Fact]
        public void ShouldResizeRendererOnceItHasStarted()
        {
            // given
            var start = new TaskCompletionSource();
            var actualWidths = new List<double>();
            var nativeMapBase = new NativeMapBase();
            nativeMapBase.Renderer = this.nativeMapRendererMock.Object;
            nativeMapBase.Frame = new Rect(x: 0, y: 0, width: 400, height: 300);

            this.nativeMapRendererMock.Setup(renderer =>
                renderer.InitializeAsync(It.IsAny<MapState>(), It.IsAny<CancellationToken>()))
                    .Returns(new ValueTask(start.Task));

            this.nativeMapRendererMock.Setup(renderer =>
                renderer.ResizeAsync(It.IsAny<MapViewport>(), It.IsAny<CancellationToken>()))
                    .Callback<MapViewport, CancellationToken>((mapViewport, _) =>
                        actualWidths.Add(mapViewport.Width));

            // when
            nativeMapBase.Handler = new Mock<IViewHandler>().Object;
            nativeMapBase.Frame = new Rect(x: 0, y: 0, width: 500, height: 300);
            int resizeCountWhileStarting = actualWidths.Count;
            start.SetResult();

            // then
            resizeCountWhileStarting.Should().Be(0);
            actualWidths.Should().Equal(500);
        }

        private static ContentPage ShowPage(NativeMapBase nativeMapBase)
        {
            var contentPage = new ContentPage();
            contentPage.Content = nativeMapBase;
            _ = new Window(contentPage);
            nativeMapBase.Frame = new Rect(x: 0, y: 0, width: 400, height: 300);
            nativeMapBase.Handler = new Mock<IViewHandler>().Object;

            return contentPage;
        }

        private sealed class ConnectionException : Exception, IMapRendererConnectionException
        { }
    }
}
