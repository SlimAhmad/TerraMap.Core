// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Platform;
using Avalonia.Threading;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Avalonia.Views.Bases;

namespace TerraMap.Avalonia.Tests.Unit.Views.Bases
{
    [Collection("Native views")]
    public sealed class NativeMapBaseTests : IDisposable
    {
        private readonly Mock<INativeMapRenderer> nativeMapRendererMock;

        public NativeMapBaseTests()
        {
            this.nativeMapRendererMock = new Mock<INativeMapRenderer>();
            NativeMapBase.HandleFactory = _ => new Mock<IPlatformHandle>().Object;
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
            var nativeView = new object();
            var actualViews = new List<object>();
            var platformHandleMock = new Mock<IPlatformHandle>();
            var testNativeMapBase = new TestNativeMapBase();
            testNativeMapBase.Renderer = this.nativeMapRendererMock.Object;
            this.nativeMapRendererMock.SetupGet(renderer => renderer.NativeView).Returns(nativeView);

            NativeMapBase.HandleFactory = view =>
            {
                actualViews.Add(view);

                return platformHandleMock.Object;
            };

            // when
            IPlatformHandle actualHandle = testNativeMapBase.CreateHandle();
            testNativeMapBase.DestroyHandle(actualHandle);

            // then
            actualHandle.Should().BeSameAs(platformHandleMock.Object);
            actualViews.Should().ContainSingle().Which.Should().BeSameAs(nativeView);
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

        private NativeMapBase CreateNativeMapBase()
        {
            var nativeMapBase = new NativeMapBase();
            nativeMapBase.Renderer = this.nativeMapRendererMock.Object;

            return nativeMapBase;
        }

        private static Window ShowWindow(NativeMapBase nativeMapBase)
        {
            var window = new Window
            {
                Width = 400,
                Height = 300,
                Content = nativeMapBase
            };

            window.Show();
            Dispatcher.UIThread.RunJobs();

            return window;
        }

        private class TestNativeMapBase : NativeMapBase
        {
            public IPlatformHandle CreateHandle() =>
                CreateNativeControlCore(new Mock<IPlatformHandle>().Object);

            public void DestroyHandle(IPlatformHandle platformHandle) =>
                DestroyNativeControlCore(platformHandle);
        }
    }
}
