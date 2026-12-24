// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Abstractions.Renderers.Exceptions;
using TerraMap.Avalonia.Views.Bases;

namespace TerraMap.Avalonia.Tests.Unit.Views.Bases
{
    [Collection("Native views")]
    public sealed partial class NativeMapBaseTests : IDisposable
    {
        private readonly Mock<INativeMapRenderer> nativeMapRendererMock;

        public NativeMapBaseTests()
        {
            this.nativeMapRendererMock = new Mock<INativeMapRenderer>();
            NativeMapBase.HandleFactory = (_, _) => new Mock<IPlatformHandle>().Object;
        }

        public void Dispose() =>
            NativeMapBase.HandleFactory = null;

        [AvaloniaFact]
        public void ShouldInitializeRendererOnceItHasASize()
        {
            // given
            int readyCount = 0;
            var mapCamera = new MapCamera();
            NativeMapBase nativeMapBase = CreateNativeMapBase();
            nativeMapBase.InitialCamera = mapCamera;
            nativeMapBase.Ready += (_, _) => readyCount++;

            // when
            Window window = ShowWindow(nativeMapBase);
            window.Width = 500;
            Dispatcher.UIThread.RunJobs();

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
        }

        [AvaloniaFact]
        public void ShouldGiveViewOfRendererToAvalonia()
        {
            // given
            var actualRequests = new List<(NativeMapBase Map, IPlatformHandle Parent)>();
            IPlatformHandle parentHandle = new Mock<IPlatformHandle>().Object;
            var platformHandleMock = new Mock<IPlatformHandle>();
            var testNativeMapBase = new TestNativeMapBase();
            testNativeMapBase.Renderer = this.nativeMapRendererMock.Object;

            NativeMapBase.HandleFactory = (nativeMapBase, parent) =>
            {
                actualRequests.Add((nativeMapBase, parent));

                return platformHandleMock.Object;
            };

            // when
            IPlatformHandle actualHandle = testNativeMapBase.CreateHandle(parentHandle);
            testNativeMapBase.DestroyHandle(actualHandle);

            // then
            actualHandle.Should().BeSameAs(platformHandleMock.Object);
            actualRequests.Should().Equal((testNativeMapBase, parentHandle));
            platformHandleMock.VerifyNoOtherCalls();
        }

        [AvaloniaFact]
        public void ShouldReportFailureIfPlatformCannotShowViews()
        {
            // given
            var actualExceptions = new List<Exception>();
            NativeMapBase nativeMapBase = CreateNativeMapBase();
            nativeMapBase.Failed += (_, eventArgs) => actualExceptions.Add(eventArgs.Exception);
            NativeMapBase.HandleFactory = null;

            // when
            ShowWindow(nativeMapBase);

            // then
            actualExceptions.Should().ContainSingle().Which.Should().BeOfType<NotSupportedException>();
            this.nativeMapRendererMock.VerifyNoOtherCalls();
        }

        [AvaloniaFact]
        public void ShouldReportOnlyFailureOfStartIfSizeChanges()
        {
            // given
            var start = new TaskCompletionSource();
            var expectedException = new InvalidOperationException();
            var actualExceptions = new List<Exception>();
            NativeMapBase nativeMapBase = CreateNativeMapBase();
            nativeMapBase.Failed += (_, eventArgs) => actualExceptions.Add(eventArgs.Exception);

            this.nativeMapRendererMock.Setup(renderer =>
                renderer.InitializeAsync(It.IsAny<MapState>(), It.IsAny<CancellationToken>()))
                    .Returns(new ValueTask(start.Task));

            this.nativeMapRendererMock.Setup(renderer =>
                renderer.ResizeAsync(It.IsAny<MapViewport>(), It.IsAny<CancellationToken>()))
                    .Returns(ValueTask.FromException(new NotSupportedException()));

            // when
            Window window = ShowWindow(nativeMapBase);
            window.Width = 500;
            Dispatcher.UIThread.RunJobs();
            start.SetException(expectedException);
            window.Width = 600;
            Dispatcher.UIThread.RunJobs();

            // then
            actualExceptions.Should().ContainSingle().Which.Should().BeSameAs(expectedException);
        }

        [AvaloniaFact]
        public void ShouldResizeRendererOnceItHasStarted()
        {
            // given
            var start = new TaskCompletionSource();
            var actualWidths = new List<double>();
            NativeMapBase nativeMapBase = CreateNativeMapBase();

            this.nativeMapRendererMock.Setup(renderer =>
                renderer.InitializeAsync(It.IsAny<MapState>(), It.IsAny<CancellationToken>()))
                    .Returns(new ValueTask(start.Task));

            this.nativeMapRendererMock.Setup(renderer =>
                renderer.ResizeAsync(It.IsAny<MapViewport>(), It.IsAny<CancellationToken>()))
                    .Callback<MapViewport, CancellationToken>((mapViewport, _) =>
                        actualWidths.Add(mapViewport.Width));

            // when
            Window window = ShowWindow(nativeMapBase);
            window.Width = 500;
            Dispatcher.UIThread.RunJobs();
            int resizeCountWhileStarting = actualWidths.Count;
            start.SetResult();
            Dispatcher.UIThread.RunJobs();

            // then
            resizeCountWhileStarting.Should().Be(0);
            actualWidths.Should().Equal(500);
        }

        [AvaloniaFact]
        public async Task ShouldStartAgainOnceConnectionReturnsAsync()
        {
            // given
            var connectionException = new ConnectionException();
            var actualExceptions = new List<Exception>();
            var ready = new TaskCompletionSource();
            NativeMapBase nativeMapBase = CreateNativeMapBase();
            nativeMapBase.ReconnectInterval = TimeSpan.FromMilliseconds(1);
            nativeMapBase.Failed += (_, eventArgs) => actualExceptions.Add(eventArgs.Exception);
            nativeMapBase.Ready += (_, _) => ready.SetResult();

            this.nativeMapRendererMock.SetupSequence(renderer =>
                renderer.InitializeAsync(It.IsAny<MapState>(), It.IsAny<CancellationToken>()))
                    .Returns(ValueTask.FromException(connectionException))
                    .Returns(ValueTask.FromException(connectionException))
                    .Returns(ValueTask.CompletedTask);

            // when
            ShowWindow(nativeMapBase);
            await ready.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);

            // then
            actualExceptions.Should().ContainSingle().Which.Should().BeSameAs(connectionException);

            this.nativeMapRendererMock.Verify(renderer =>
                renderer.InitializeAsync(It.IsAny<MapState>(), It.IsAny<CancellationToken>()),
                    Times.Exactly(3));
        }

        [AvaloniaFact]
        public async Task ShouldStartAgainOnlyWhileItIsOnTheScreenAsync()
        {
            // given
            int startCount = 0;
            NativeMapBase nativeMapBase = CreateNativeMapBase();
            nativeMapBase.ReconnectInterval = TimeSpan.FromMilliseconds(50);

            this.nativeMapRendererMock.Setup(renderer =>
                renderer.InitializeAsync(It.IsAny<MapState>(), It.IsAny<CancellationToken>()))
                    .Callback(() => startCount++)
                    .Returns(() => ValueTask.FromException(new ConnectionException()));

            // when
            Window window = ShowWindow(nativeMapBase);
            window.Content = null;
            await Task.Delay(millisecondsDelay: 300, TestContext.Current.CancellationToken);
            int startCountAfterLeaving = startCount;
            window.Content = nativeMapBase;
            Dispatcher.UIThread.RunJobs();

            // then
            startCountAfterLeaving.Should().Be(1);
            startCount.Should().BeGreaterThan(1);
        }

        [AvaloniaFact]
        public void ShouldLeaveClearWindowForMapUnderControls()
        {
            // given
            NativeMapBase nativeMapBase = CreateNativeMapBase();
            Window window = ShowWindow(CreateMapWithButton(nativeMapBase));
            window.Background = Brushes.Red;

            // when
            using WriteableBitmap frame = window.CaptureRenderedFrame();

            // then
            GetPixel(frame, x: 50, y: 50).Should().Be(0);
            GetPixel(frame, x: 380, y: 280).Should().Be(Colors.Blue.ToUInt32());
        }

        [AvaloniaFact]
        public void ShouldTellWhereControlsCoverMap()
        {
            // given
            NativeMapBase nativeMapBase = CreateNativeMapBase();
            Window window = ShowWindow(CreateMapWithButton(nativeMapBase));
            using WriteableBitmap frame = window.CaptureRenderedFrame();

            // when
            bool isMapCovered = nativeMapBase.IsCoveredAt(new Point(x: 50, y: 50));
            bool isButtonCovering = nativeMapBase.IsCoveredAt(new Point(x: 380, y: 280));

            // then
            isMapCovered.Should().BeFalse();
            isButtonCovering.Should().BeTrue();
        }

        private static Grid CreateMapWithButton(NativeMapBase nativeMapBase)
        {
            var button = new Border
            {
                Width = 60,
                Height = 60,
                Background = Brushes.Blue,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Bottom
            };

            // The panel behind the map must not count as something that covers it.
            var panel = new Border();
            panel.Background = Brushes.Green;

            var grid = new Grid();
            grid.Children.AddRange([panel, nativeMapBase, button]);

            return grid;
        }

        private static uint GetPixel(WriteableBitmap frame, int x, int y)
        {
            using ILockedFramebuffer framebuffer = frame.Lock();
            int offset = y * framebuffer.RowBytes + x * 4;
            uint pixel = (uint)Marshal.ReadInt32(framebuffer.Address, offset);

            return framebuffer.Format == PixelFormat.Rgba8888
                ? pixel & 0xFF00FF00 | (pixel & 0xFF) << 16 | pixel >> 16 & 0xFF
                : pixel;
        }

        private NativeMapBase CreateNativeMapBase()
        {
            var nativeMapBase = new NativeMapBase();
            nativeMapBase.Renderer = this.nativeMapRendererMock.Object;

            return nativeMapBase;
        }

        private static Window ShowWindow(Control control)
        {
            var window = new Window
            {
                Width = 400,
                Height = 300,
                Content = control
            };

            window.Show();
            Dispatcher.UIThread.RunJobs();

            return window;
        }

        private sealed class ConnectionException : Exception, IMapRendererConnectionException
        { }

        private class TestNativeMapBase : NativeMapBase
        {
            public IPlatformHandle CreateHandle(IPlatformHandle parentHandle) =>
                CreateNativeControlCore(parentHandle);

            public void DestroyHandle(IPlatformHandle platformHandle) =>
                DestroyNativeControlCore(platformHandle);
        }
    }
}
