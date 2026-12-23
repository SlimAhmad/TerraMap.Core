// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Graphics;
using Moq;
using SkiaSharp;
using SkiaSharp.Views.Maui;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Maui.Tests.Unit.Dispatchers;
using TerraMap.Maui.Views.Bases;
using TerraMap.Views.Models.Components;

namespace TerraMap.Maui.Tests.Unit.Views.Bases
{
    public class OverlayBaseTests
    {
        private readonly Mock<IOverlayMapRenderer> mapRendererMock;

        public OverlayBaseTests()
        {
            DispatcherProvider.SetCurrent(new ImmediateDispatcherProvider());
            this.mapRendererMock = new Mock<IOverlayMapRenderer>();
            SetupPoint(new ScreenPoint(X: 200, Y: 150));

            this.mapRendererMock.Setup(renderer =>
                renderer.RetrieveCoordinateAsync(It.IsAny<ScreenPoint>(), It.IsAny<CancellationToken>()))
                    .Returns((ScreenPoint screenPoint, CancellationToken _) =>
                        ValueTask.FromResult(new Coordinate { Latitude = screenPoint.Y, Longitude = screenPoint.X }));
        }

        [Fact]
        public void ShouldStayAbovePlaceAndFollowIt()
        {
            // given
            TestOverlayBase overlayBase = CreateOverlayBase();
            overlayBase.Distance = 5;

            // when
            var firstTranslation = new Point(overlayBase.TranslationX, overlayBase.TranslationY);
            SetupPoint(new ScreenPoint(X: 210, Y: 160));
            this.mapRendererMock.Raise(renderer => renderer.PlacesMoved += null, EventArgs.Empty);

            // then
            firstTranslation.Should().Be(new Point(x: 180, y: 115));
            overlayBase.TranslationX.Should().Be(190);
            overlayBase.TranslationY.Should().Be(125);
            overlayBase.IsVisible.Should().BeTrue();
            overlayBase.Opacity.Should().Be(1);
        }

        [Fact]
        public void ShouldBeTransparentUntilItsSizeIsKnown()
        {
            // given . when
            var overlayBase = new TestOverlayBase();
            overlayBase.Anchor = new MapAnchor();
            overlayBase.Renderer = this.mapRendererMock.Object;

            // then
            overlayBase.IsVisible.Should().BeTrue();
            overlayBase.Opacity.Should().Be(0);
        }

        [Fact]
        public void ShouldHideIfFeatureIsNotThere()
        {
            // given
            SetupPoint(screenPoint: null);

            // when
            TestOverlayBase overlayBase = CreateOverlayBase();

            // then
            overlayBase.IsVisible.Should().BeFalse();
        }

        [Fact]
        public void ShouldStopFollowingMapWhenItLosesRenderer()
        {
            // given
            TestOverlayBase overlayBase = CreateOverlayBase();

            // when
            overlayBase.Renderer = null;

            // then
            overlayBase.IsVisible.Should().BeFalse();

            this.mapRendererMock.VerifyRemove(renderer =>
                renderer.PlacesMoved -= It.IsAny<EventHandler>(),
                    Times.Once);
        }

        [Fact]
        public void ShouldMoveWithPointer()
        {
            // given
            TestOverlayBase overlayBase = CreateOverlayBase();
            List<OverlayMovedEventArgs> actualMoves = ListenToMoves(overlayBase);

            // when
            overlayBase.DragLayer.RaiseTouch(SKTouchAction.Pressed, x: 15, y: 20);
            overlayBase.DragLayer.RaiseTouch(SKTouchAction.Moved, x: 45, y: 30);
            overlayBase.DragLayer.RaiseTouch(SKTouchAction.Moved, x: 25, y: 20);
            overlayBase.DragLayer.RaiseTouch(SKTouchAction.Released, x: 15, y: 20);
            overlayBase.DragLayer.RaiseTouch(SKTouchAction.Moved, x: 90, y: 90);

            // then
            overlayBase.TranslationX.Should().Be(220);
            overlayBase.TranslationY.Should().Be(130);
            actualMoves.Should().HaveCount(3);
            actualMoves[1].IsFinished.Should().BeFalse();
            actualMoves[2].IsFinished.Should().BeTrue();

            actualMoves[2].Coordinate.Should().BeEquivalentTo(
                new Coordinate { Latitude = 160, Longitude = 240 });
        }

        [Fact]
        public void ShouldReturnToPlaceIfPlatformTakesPointer()
        {
            // given
            TestOverlayBase overlayBase = CreateOverlayBase();
            overlayBase.DragLayer.RaiseTouch(SKTouchAction.Pressed, x: 15, y: 20);
            overlayBase.DragLayer.RaiseTouch(SKTouchAction.Moved, x: 45, y: 30);

            // when
            overlayBase.DragLayer.RaiseTouch(SKTouchAction.Cancelled, x: 15, y: 20);

            // then
            overlayBase.TranslationX.Should().Be(180);
            overlayBase.TranslationY.Should().Be(120);
        }

        [Fact]
        public void ShouldIgnoreOtherPointers()
        {
            // given
            TestOverlayBase overlayBase = CreateOverlayBase();
            List<OverlayMovedEventArgs> actualMoves = ListenToMoves(overlayBase);

            // when
            overlayBase.DragLayer.RaiseTouch(SKTouchAction.Pressed, x: 15, y: 20);
            overlayBase.DragLayer.RaiseTouch(SKTouchAction.Pressed, x: 5, y: 5, pointerId: 2);
            overlayBase.DragLayer.RaiseTouch(SKTouchAction.Moved, x: 90, y: 90, pointerId: 2);

            // then
            actualMoves.Should().BeEmpty();
        }

        private TestOverlayBase CreateOverlayBase()
        {
            var overlayBase = new TestOverlayBase();
            overlayBase.Frame = new Rect(x: 0, y: 0, width: 40, height: 30);
            overlayBase.Anchor = new MapAnchor();
            overlayBase.Renderer = this.mapRendererMock.Object;

            return overlayBase;
        }

        private static List<OverlayMovedEventArgs> ListenToMoves(OverlayBase overlayBase)
        {
            var overlayMoves = new List<OverlayMovedEventArgs>();
            overlayBase.Moved += (_, eventArgs) => overlayMoves.Add(eventArgs);

            return overlayMoves;
        }

        private void SetupPoint(ScreenPoint? screenPoint)
        {
            this.mapRendererMock.Setup(renderer =>
                renderer.RetrieveScreenPointAsync(It.IsAny<MapAnchor>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(screenPoint);
        }

        private class TestOverlayBase : OverlayBase
        {
            public TestOverlayBase()
            {
                Content = DragLayer;
                UseDragLayer(DragLayer);
            }

            public TestDragLayerBase DragLayer { get; } = new TestDragLayerBase();
        }

        private class TestDragLayerBase : DragLayerBase
        {
            public void RaiseTouch(SKTouchAction touchAction, float x, float y, long pointerId = 1) =>
                OnTouch(new SKTouchEventArgs(pointerId, touchAction, new SKPoint(x, y), inContact: true));
        }
    }
}
