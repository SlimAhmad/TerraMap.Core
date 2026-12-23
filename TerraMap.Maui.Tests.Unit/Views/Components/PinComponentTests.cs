// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Maui.Controls;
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
using TerraMap.Maui.Views.Components;

namespace TerraMap.Maui.Tests.Unit.Views.Components
{
    public class PinComponentTests
    {
        private readonly Mock<IOverlayMapRenderer> mapRendererMock;
        private readonly List<Coordinate> chosenCoordinates;

        public PinComponentTests()
        {
            DispatcherProvider.SetCurrent(new ImmediateDispatcherProvider());
            this.mapRendererMock = new Mock<IOverlayMapRenderer>();
            this.chosenCoordinates = [];

            this.mapRendererMock.Setup(renderer =>
                renderer.RetrieveScreenPointAsync(It.IsAny<MapAnchor>(), It.IsAny<CancellationToken>()))
                    .Returns((MapAnchor mapAnchor, CancellationToken _) =>
                        ValueTask.FromResult<ScreenPoint?>(
                            new ScreenPoint(mapAnchor.Coordinate.Longitude, mapAnchor.Coordinate.Latitude)));

            this.mapRendererMock.Setup(renderer =>
                renderer.RetrieveCoordinateAsync(It.IsAny<ScreenPoint>(), It.IsAny<CancellationToken>()))
                    .Returns((ScreenPoint screenPoint, CancellationToken _) =>
                        ValueTask.FromResult(CreateCoordinate(screenPoint.X, screenPoint.Y)));
        }

        [Fact]
        public void ShouldChoosePlaceByDragging()
        {
            // given
            Coordinate expectedCoordinate = CreateCoordinate(longitude: 250, latitude: 180);
            PinComponent pinComponent = CreatePinComponent();
            pinComponent.Coordinate = CreateCoordinate(longitude: 200, latitude: 150);

            // when
            RaiseTouch(pinComponent, SKTouchAction.Pressed, x: 16, y: 20);
            RaiseTouch(pinComponent, SKTouchAction.Moved, x: 66, y: 50);
            int earlyCount = this.chosenCoordinates.Count;
            Coordinate earlyCoordinate = pinComponent.Coordinate;
            RaiseTouch(pinComponent, SKTouchAction.Released, x: 16, y: 20);

            // then
            earlyCount.Should().Be(0);
            earlyCoordinate.Should().BeEquivalentTo(expectedCoordinate);
            pinComponent.Coordinate.Should().BeEquivalentTo(expectedCoordinate);
            this.chosenCoordinates.Should().ContainSingle().Which.Should().BeEquivalentTo(expectedCoordinate);
            pinComponent.TranslationX.Should().Be(234);
            pinComponent.TranslationY.Should().Be(138);
        }

        [Fact]
        public void ShouldKeepPopupAttachedWhileItMoves()
        {
            // given
            PinComponent pinComponent = CreatePinComponent();
            pinComponent.Coordinate = CreateCoordinate(longitude: 200, latitude: 150);
            var popupComponent = new PopupComponent();
            popupComponent.Frame = new Rect(x: 0, y: 0, width: 100, height: 60);
            popupComponent.Distance = 42;
            popupComponent.Renderer = this.mapRendererMock.Object;

            popupComponent.SetBinding(
                PopupComponent.CoordinateProperty,
                static (PinComponent pin) => pin.Coordinate,
                source: pinComponent);

            // when
            RaiseTouch(pinComponent, SKTouchAction.Pressed, x: 16, y: 20);
            RaiseTouch(pinComponent, SKTouchAction.Moved, x: 66, y: 50);

            // then
            pinComponent.TranslationX.Should().Be(234);
            pinComponent.TranslationY.Should().Be(138);
            popupComponent.IsVisible.Should().BeTrue();
            popupComponent.TranslationX.Should().Be(200);
            popupComponent.TranslationY.Should().Be(78);
        }

        [Fact]
        public void ShouldHaveNewCoordinateWhenItReportsMove()
        {
            // given
            Coordinate reportedCoordinate = null;
            PinComponent pinComponent = CreatePinComponent();
            pinComponent.Coordinate = CreateCoordinate(longitude: 200, latitude: 150);
            pinComponent.Moved += (_, _) => reportedCoordinate = pinComponent.Coordinate;

            // when
            RaiseTouch(pinComponent, SKTouchAction.Pressed, x: 16, y: 20);
            RaiseTouch(pinComponent, SKTouchAction.Moved, x: 66, y: 50);

            // then
            reportedCoordinate.Should().BeEquivalentTo(CreateCoordinate(longitude: 250, latitude: 180));
        }

        [Fact]
        public void ShouldAppearWhereUserTapsMap()
        {
            // given
            Coordinate tappedCoordinate = CreateCoordinate(longitude: 100, latitude: 90);
            PinComponent pinComponent = CreatePinComponent();
            pinComponent.IsMovedByTap = true;
            bool wasVisible = pinComponent.IsVisible;

            // when
            TapMap(tappedCoordinate);

            // then
            wasVisible.Should().BeFalse();
            pinComponent.IsVisible.Should().BeTrue();
            pinComponent.Coordinate.Should().BeSameAs(tappedCoordinate);
            this.chosenCoordinates.Should().ContainSingle().Which.Should().BeSameAs(tappedCoordinate);
        }

        [Fact]
        public void ShouldIgnoreTapsUnlessTheyMoveIt()
        {
            // given
            PinComponent pinComponent = CreatePinComponent();

            // when
            TapMap(CreateCoordinate(longitude: 100, latitude: 90));

            // then
            pinComponent.Coordinate.Should().BeNull();
            this.chosenCoordinates.Should().BeEmpty();
        }

        [Fact]
        public void ShouldIgnoreTapsAfterItLeavesMap()
        {
            // given
            PinComponent pinComponent = CreatePinComponent();
            pinComponent.IsMovedByTap = true;

            // when
            pinComponent.Renderer = null;
            TapMap(CreateCoordinate(longitude: 100, latitude: 90));

            // then
            this.chosenCoordinates.Should().BeEmpty();
        }

        [Fact]
        public void ShouldShowOwnPin()
        {
            // given
            var ownPin = new Border();
            PinComponent pinComponent = CreatePinComponent();

            // when
            pinComponent.PinContent = ownPin;

            // then
            pinComponent.FindByName<ContentView>("CustomPin").Content.Should().BeSameAs(ownPin);
            pinComponent.FindByName<Grid>("DefaultPin").IsVisible.Should().BeFalse();
        }

        [Fact]
        public void ShouldLetTouchesThroughIfItIsNotDraggable()
        {
            // given
            PinComponent pinComponent = CreatePinComponent();
            DragLayerBase dragLayer = pinComponent.FindByName<DragLayerBase>("DragLayer");
            bool wasTransparent = dragLayer.InputTransparent;

            // when
            pinComponent.IsDraggable = false;

            // then
            wasTransparent.Should().BeFalse();
            dragLayer.InputTransparent.Should().BeTrue();
        }

        [Fact]
        public void ShouldTellScreenReadersItsLabel()
        {
            // given
            PinComponent pinComponent = CreatePinComponent();

            // when
            pinComponent.Label = "Pickup point";

            // then
            DragLayerBase dragLayer = pinComponent.FindByName<DragLayerBase>("DragLayer");
            SemanticProperties.GetDescription(dragLayer).Should().Be("Pickup point");
        }

        private PinComponent CreatePinComponent()
        {
            var pinComponent = new PinComponent();
            pinComponent.Frame = new Rect(x: 0, y: 0, width: 32, height: 42);
            pinComponent.Renderer = this.mapRendererMock.Object;
            pinComponent.Chosen += (_, eventArgs) => this.chosenCoordinates.Add(eventArgs.Coordinate);

            return pinComponent;
        }

        private static Coordinate CreateCoordinate(double longitude, double latitude)
        {
            return new Coordinate
            {
                Latitude = latitude,
                Longitude = longitude
            };
        }

        private static void RaiseTouch(PinComponent pinComponent, SKTouchAction touchAction, float x, float y)
        {
            DragLayerBase dragLayer = pinComponent.FindByName<DragLayerBase>("DragLayer");
            dragLayer.FollowTouch(new SKTouchEventArgs(id: 1, touchAction, new SKPoint(x, y), inContact: true));
        }

        private void TapMap(Coordinate coordinate)
        {
            this.mapRendererMock.Raise(
                renderer => renderer.MapTapped += null,
                new MapTappedEventArgs(new ScreenPoint(X: 0, Y: 0), coordinate));
        }
    }
}
