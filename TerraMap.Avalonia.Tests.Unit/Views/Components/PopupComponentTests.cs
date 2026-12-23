// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using System.Threading;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Avalonia.Views.Components;

namespace TerraMap.Avalonia.Tests.Unit.Views.Components
{
    public class PopupComponentTests
    {
        private readonly Mock<IOverlayMapRenderer> mapRendererMock;

        public PopupComponentTests()
        {
            this.mapRendererMock = new Mock<IOverlayMapRenderer>();

            this.mapRendererMock.Setup(renderer =>
                renderer.RetrieveScreenPointAsync(It.IsAny<MapAnchor>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(new ScreenPoint(X: 200, Y: 150));
        }

        [AvaloniaFact]
        public void ShouldShowTitleAndTextAbovePlace()
        {
            // given
            var coordinate = new Coordinate();
            PopupComponent popupComponent = CreatePopupComponent();
            popupComponent.Coordinate = coordinate;
            popupComponent.Title = "Pickup";
            popupComponent.Text = "Broad Street";
            popupComponent.Distance = 20;

            // when
            ShowWindow(popupComponent);

            // then
            popupComponent.FindControl<TextBlock>("TitleText").Text.Should().Be("Pickup");
            popupComponent.FindControl<TextBlock>("BodyText").Text.Should().Be("Broad Street");
            popupComponent.Child.IsVisible.Should().BeTrue();
            popupComponent.Child.Bounds.Bottom.Should().BeApproximately(130, precision: 1);
            popupComponent.Child.Bounds.Center.X.Should().BeApproximately(200, precision: 1);
            VerifyAnchorUsed(mapAnchor => mapAnchor.Coordinate == coordinate);
        }

        [AvaloniaFact]
        public void ShouldFollowMarker()
        {
            // given
            PopupComponent popupComponent = CreatePopupComponent();
            popupComponent.MarkerId = "car-1";

            // when
            ShowWindow(popupComponent);

            // then
            VerifyAnchorUsed(mapAnchor => mapAnchor.FeatureId == "car-1" && mapAnchor.SourceId == "markers");
        }

        [AvaloniaFact]
        public void ShouldShowOwnContentAndColors()
        {
            // given
            var ownContent = new TextBlock();
            PopupComponent popupComponent = CreatePopupComponent();
            popupComponent.MarkerId = "car-1";
            popupComponent.Title = "Car";
            popupComponent.PopupContent = ownContent;
            popupComponent.Background = Brushes.Black;
            popupComponent.Foreground = Brushes.Yellow;

            // when
            ShowWindow(popupComponent);

            // then
            Border frame = popupComponent.FindControl<Border>("Frame");
            popupComponent.FindControl<Decorator>("CustomContent").Child.Should().BeSameAs(ownContent);
            popupComponent.FindControl<StackPanel>("SimpleContent").IsVisible.Should().BeFalse();
            frame.Background.Should().BeSameAs(Brushes.Black);
            ownContent.GetValue(TextElement.ForegroundProperty).Should().BeSameAs(Brushes.Yellow);
        }

        [AvaloniaFact]
        public void ShouldShowOwnContentWithoutFrame()
        {
            // given
            PopupComponent popupComponent = CreatePopupComponent();
            popupComponent.MarkerId = "car-1";

            // when
            popupComponent.HasFrame = false;
            popupComponent.HasCloseButton = false;
            ShowWindow(popupComponent);

            // then
            Border frame = popupComponent.FindControl<Border>("Frame");
            frame.Background.Should().BeNull();
            frame.Padding.Should().Be(new Thickness(uniformLength: 0));
            popupComponent.FindControl<Control>("Arrow").IsVisible.Should().BeFalse();
            popupComponent.FindControl<Button>("CloseButton").IsVisible.Should().BeFalse();
        }

        [AvaloniaFact]
        public void ShouldCloseAndOpenAgain()
        {
            // given
            PopupComponent popupComponent = CreatePopupComponent();
            popupComponent.MarkerId = "car-1";
            ShowWindow(popupComponent);
            var clickEventArgs = new RoutedEventArgs(Button.ClickEvent);

            // when
            popupComponent.FindControl<Button>("CloseButton").RaiseEvent(clickEventArgs);
            Dispatcher.UIThread.RunJobs();
            bool wasOpen = popupComponent.IsOpen;
            bool wasVisible = popupComponent.Child.IsVisible;
            popupComponent.IsOpen = true;
            Dispatcher.UIThread.RunJobs();

            // then
            wasOpen.Should().BeFalse();
            wasVisible.Should().BeFalse();
            popupComponent.Child.IsVisible.Should().BeTrue();
        }

        [AvaloniaFact]
        public void ShouldHideWithoutPlaceOrMarker()
        {
            // given
            PopupComponent popupComponent = CreatePopupComponent();

            // when
            ShowWindow(popupComponent);

            // then
            popupComponent.Child.IsVisible.Should().BeFalse();
        }

        [AvaloniaFact]
        public void ShouldTellScreenReadersItsName()
        {
            // given
            PopupComponent popupComponent = CreatePopupComponent();

            // when
            popupComponent.Title = "Pickup";
            popupComponent.CloseText = "Close pickup";

            // then
            AutomationPeer popupPeer = ControlAutomationPeer.CreatePeerForElement(popupComponent);
            Button closeButton = popupComponent.FindControl<Button>("CloseButton");
            popupPeer.GetName().Should().Be("Pickup");
            popupPeer.IsContentElement().Should().BeTrue();
            popupPeer.GetAutomationControlType().Should().Be(AutomationControlType.Group);
            AutomationProperties.GetName(closeButton).Should().Be("Close pickup");
        }

        private PopupComponent CreatePopupComponent()
        {
            var popupComponent = new PopupComponent();
            popupComponent.Renderer = this.mapRendererMock.Object;

            return popupComponent;
        }

        private static void ShowWindow(Control control)
        {
            var window = new Window
            {
                Width = 400,
                Height = 300,
                Content = control
            };

            window.Show();
            Dispatcher.UIThread.RunJobs();
        }

        private void VerifyAnchorUsed(Expression<Func<MapAnchor, bool>> anchorExpression)
        {
            this.mapRendererMock.Verify(renderer =>
                renderer.RetrieveScreenPointAsync(It.Is(anchorExpression), It.IsAny<CancellationToken>()),
                    Times.AtLeastOnce);
        }
    }
}
