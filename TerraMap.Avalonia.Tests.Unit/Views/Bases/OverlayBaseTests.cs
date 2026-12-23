// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Avalonia.Views.Bases;
using TerraMap.Views.Models.Components;

namespace TerraMap.Avalonia.Tests.Unit.Views.Bases
{
    public class OverlayBaseTests
    {
        private readonly Mock<IOverlayMapRenderer> mapRendererMock;

        public OverlayBaseTests()
        {
            this.mapRendererMock = new Mock<IOverlayMapRenderer>();
            SetupPoint(new ScreenPoint(X: 200, Y: 150));

            this.mapRendererMock.Setup(renderer =>
                renderer.RetrieveCoordinateAsync(It.IsAny<ScreenPoint>(), It.IsAny<CancellationToken>()))
                    .Returns((ScreenPoint screenPoint, CancellationToken _) =>
                        ValueTask.FromResult(new Coordinate { Latitude = screenPoint.Y, Longitude = screenPoint.X }));
        }

        [AvaloniaFact]
        public void ShouldShowChildAbovePlaceAndFollowIt()
        {
            // given
            OverlayBase overlayBase = CreateOverlayBase();
            overlayBase.Distance = 5;

            // when
            ShowWindow(overlayBase);
            Rect firstBounds = overlayBase.Child.Bounds;
            SetupPoint(new ScreenPoint(X: 210, Y: 160));
            this.mapRendererMock.Raise(renderer => renderer.PlacesMoved += null, EventArgs.Empty);
            Dispatcher.UIThread.RunJobs();

            // then
            firstBounds.Should().Be(new Rect(x: 180, y: 115, width: 40, height: 30));
            overlayBase.Child.Bounds.Should().Be(new Rect(x: 190, y: 125, width: 40, height: 30));
        }

        [AvaloniaFact]
        public void ShouldHideChildIfFeatureIsNotThere()
        {
            // given
            SetupPoint(screenPoint: null);
            OverlayBase overlayBase = CreateOverlayBase();

            // when
            ShowWindow(overlayBase);

            // then
            overlayBase.Child.IsVisible.Should().BeFalse();
        }

        [AvaloniaFact]
        public void ShouldStopFollowingMapWhenItLeavesWindow()
        {
            // given
            OverlayBase overlayBase = CreateOverlayBase();
            Window window = ShowWindow(overlayBase);

            // when
            window.Content = null;
            Dispatcher.UIThread.RunJobs();

            // then
            this.mapRendererMock.VerifyRemove(renderer =>
                renderer.PlacesMoved -= It.IsAny<EventHandler>(),
                    Times.Once);
        }

        [AvaloniaFact]
        public void ShouldMoveChildWhenDragged()
        {
            // given
            OverlayBase overlayBase = CreateOverlayBase();
            overlayBase.IsDraggable = true;
            List<OverlayMovedEventArgs> actualMoves = ListenToMoves(overlayBase);
            Window window = ShowWindow(overlayBase);

            // when
            window.MouseDown(new Point(x: 195, y: 140), MouseButton.Left);
            window.MouseMove(new Point(x: 225, y: 150));
            window.MouseUp(new Point(x: 225, y: 150), MouseButton.Left);
            window.MouseMove(new Point(x: 300, y: 200));

            // then
            actualMoves.Should().HaveCount(2);
            actualMoves[0].IsFinished.Should().BeFalse();
            actualMoves[1].IsFinished.Should().BeTrue();

            actualMoves[1].Coordinate.Should().BeEquivalentTo(
                new Coordinate { Latitude = 160, Longitude = 230 });

            overlayBase.Child.IsFocused.Should().BeTrue();
        }

        [AvaloniaTheory]
        [InlineData(Key.Left, 190, 150)]
        [InlineData(Key.Right, 210, 150)]
        [InlineData(Key.Up, 200, 140)]
        [InlineData(Key.Down, 200, 160)]
        public void ShouldMoveChildWithArrowKeys(Key key, double expectedLongitude, double expectedLatitude)
        {
            // given
            OverlayBase overlayBase = CreateOverlayBase();
            overlayBase.IsDraggable = true;
            List<OverlayMovedEventArgs> actualMoves = ListenToMoves(overlayBase);
            Window window = ShowWindow(overlayBase);
            overlayBase.Child.Focus();

            // when
            window.KeyPress(key, RawInputModifiers.None, PhysicalKey.None, keySymbol: null);

            // then
            OverlayMovedEventArgs actualMove = actualMoves.Should().ContainSingle().Subject;
            actualMove.IsFinished.Should().BeTrue();
            actualMove.Coordinate.Longitude.Should().Be(expectedLongitude);
            actualMove.Coordinate.Latitude.Should().Be(expectedLatitude);
        }

        [AvaloniaFact]
        public void ShouldNotMoveChildIfItIsNotDraggable()
        {
            // given
            OverlayBase overlayBase = CreateOverlayBase();
            List<OverlayMovedEventArgs> actualMoves = ListenToMoves(overlayBase);
            Window window = ShowWindow(overlayBase);

            // when
            window.MouseDown(new Point(x: 195, y: 140), MouseButton.Left);
            window.MouseMove(new Point(x: 225, y: 150));
            window.MouseUp(new Point(x: 225, y: 150), MouseButton.Left);

            // then
            actualMoves.Should().BeEmpty();
            overlayBase.Child.Focusable.Should().BeFalse();
        }

        [AvaloniaFact]
        public void ShouldLetPointerReachMapBesideChild()
        {
            // given
            int pressedCount = 0;
            var map = new Border();
            map.Background = Brushes.Green;
            map.PointerPressed += (_, _) => pressedCount++;
            var panel = new Panel();
            panel.Children.Add(map);
            panel.Children.Add(CreateOverlayBase());
            Window window = ShowWindow(panel);

            // when
            window.MouseDown(new Point(x: 195, y: 140), MouseButton.Left);
            window.MouseUp(new Point(x: 195, y: 140), MouseButton.Left);
            int coveredPressedCount = pressedCount;
            window.MouseDown(new Point(x: 20, y: 20), MouseButton.Left);

            // then
            coveredPressedCount.Should().Be(0);
            pressedCount.Should().Be(1);
        }

        private OverlayBase CreateOverlayBase()
        {
            return new OverlayBase
            {
                Renderer = this.mapRendererMock.Object,
                Anchor = new MapAnchor(),

                Child = new Border
                {
                    Background = Brushes.Red,
                    Width = 40,
                    Height = 30
                }
            };
        }

        private static List<OverlayMovedEventArgs> ListenToMoves(OverlayBase overlayBase)
        {
            var overlayMoves = new List<OverlayMovedEventArgs>();
            overlayBase.Moved += (_, eventArgs) => overlayMoves.Add(eventArgs);

            return overlayMoves;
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
            window.CaptureRenderedFrame()?.Dispose();

            return window;
        }

        private void SetupPoint(ScreenPoint? screenPoint)
        {
            this.mapRendererMock.Setup(renderer =>
                renderer.RetrieveScreenPointAsync(It.IsAny<MapAnchor>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(screenPoint);
        }
    }
}
