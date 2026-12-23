// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Avalonia.Views.Components;

namespace TerraMap.Avalonia.Tests.Unit.Views.Components
{
    public class PinComponentTests
    {
        private readonly Mock<IOverlayMapRenderer> mapRendererMock;
        private readonly List<Coordinate> chosenCoordinates;

        public PinComponentTests()
        {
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

        [AvaloniaFact]
        public void ShouldChoosePlaceByDragging()
        {
            // given
            Coordinate expectedCoordinate = CreateCoordinate(longitude: 250, latitude: 180);
            PinComponent pinComponent = CreatePinComponent();
            pinComponent.Coordinate = CreateCoordinate(longitude: 200, latitude: 150);
            Window window = ShowWindow(pinComponent);

            // when
            window.MouseDown(new Point(x: 200, y: 130), MouseButton.Left);
            window.MouseMove(new Point(x: 250, y: 160));
            int earlyCount = this.chosenCoordinates.Count;
            Coordinate earlyCoordinate = pinComponent.Coordinate;
            window.MouseUp(new Point(x: 250, y: 160), MouseButton.Left);
            Dispatcher.UIThread.RunJobs();

            // then
            earlyCount.Should().Be(0);
            earlyCoordinate.Should().BeEquivalentTo(expectedCoordinate);
            pinComponent.Coordinate.Should().BeEquivalentTo(expectedCoordinate);
            this.chosenCoordinates.Should().ContainSingle().Which.Should().BeEquivalentTo(expectedCoordinate);
            pinComponent.Child.Bounds.Bottom.Should().Be(180);
        }

        [AvaloniaFact]
        public void ShouldHaveNewCoordinateWhenItReportsMove()
        {
            // given
            Coordinate reportedCoordinate = null;
            PinComponent pinComponent = CreatePinComponent();
            pinComponent.Coordinate = CreateCoordinate(longitude: 200, latitude: 150);
            pinComponent.Moved += (_, _) => reportedCoordinate = pinComponent.Coordinate;
            Window window = ShowWindow(pinComponent);

            // when
            window.MouseDown(new Point(x: 200, y: 130), MouseButton.Left);
            window.MouseMove(new Point(x: 250, y: 160));

            // then
            reportedCoordinate.Should().BeEquivalentTo(CreateCoordinate(longitude: 250, latitude: 180));
        }

        [AvaloniaFact]
        public void ShouldAppearWhereUserTapsMap()
        {
            // given
            Coordinate tappedCoordinate = CreateCoordinate(longitude: 100, latitude: 90);
            PinComponent pinComponent = CreatePinComponent();
            pinComponent.IsMovedByTap = true;
            ShowWindow(pinComponent);
            bool wasVisible = pinComponent.Child.IsVisible;

            // when
            TapMap(tappedCoordinate);

            // then
            wasVisible.Should().BeFalse();
            pinComponent.Child.IsVisible.Should().BeTrue();
            pinComponent.Coordinate.Should().BeSameAs(tappedCoordinate);
            this.chosenCoordinates.Should().ContainSingle().Which.Should().BeSameAs(tappedCoordinate);
        }

        [AvaloniaFact]
        public void ShouldIgnoreTapsUnlessTheyMoveIt()
        {
            // given
            PinComponent pinComponent = CreatePinComponent();
            ShowWindow(pinComponent);

            // when
            TapMap(CreateCoordinate(longitude: 100, latitude: 90));

            // then
            pinComponent.Coordinate.Should().BeNull();
            this.chosenCoordinates.Should().BeEmpty();
        }

        [AvaloniaFact]
        public void ShouldIgnoreTapsAfterItLeavesWindow()
        {
            // given
            PinComponent pinComponent = CreatePinComponent();
            pinComponent.IsMovedByTap = true;
            Window window = ShowWindow(pinComponent);

            // when
            window.Content = null;
            TapMap(CreateCoordinate(longitude: 100, latitude: 90));

            // then
            this.chosenCoordinates.Should().BeEmpty();
        }

        [AvaloniaFact]
        public void ShouldShowOwnPin()
        {
            // given
            var ownPin = new Border();
            PinComponent pinComponent = CreatePinComponent();

            // when
            pinComponent.PinContent = ownPin;

            // then
            pinComponent.FindControl<Decorator>("CustomPin").Child.Should().BeSameAs(ownPin);
            pinComponent.FindControl<Canvas>("DefaultPin").IsVisible.Should().BeFalse();
        }

        [AvaloniaFact]
        public void ShouldTellScreenReadersHowToMoveIt()
        {
            // given
            PinComponent pinComponent = CreatePinComponent();

            // when
            pinComponent.Label = "Pickup point";

            // then
            Border pin = pinComponent.FindControl<Border>("Pin");
            AutomationPeer pinPeer = ControlAutomationPeer.CreatePeerForElement(pin);
            pin.Focusable.Should().BeTrue();
            pinPeer.GetName().Should().Be("Pickup point");
            pinPeer.IsContentElement().Should().BeTrue();
            AutomationProperties.GetHelpText(pin).Should().Be(pinComponent.MovableText);
        }

        private PinComponent CreatePinComponent()
        {
            var pinComponent = new PinComponent();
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

        private void TapMap(Coordinate coordinate)
        {
            this.mapRendererMock.Raise(
                renderer => renderer.MapTapped += null,
                new MapTappedEventArgs(new ScreenPoint(X: 0, Y: 0), coordinate));

            Dispatcher.UIThread.RunJobs();
        }
    }
}
