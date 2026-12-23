// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using System.Threading;
using FluentAssertions;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Graphics;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Maui.Tests.Unit.Dispatchers;
using TerraMap.Maui.Views.Components;

namespace TerraMap.Maui.Tests.Unit.Views.Components
{
    public class PopupComponentTests
    {
        private readonly Mock<IOverlayMapRenderer> mapRendererMock;

        public PopupComponentTests()
        {
            DispatcherProvider.SetCurrent(new ImmediateDispatcherProvider());
            this.mapRendererMock = new Mock<IOverlayMapRenderer>();

            this.mapRendererMock.Setup(renderer =>
                renderer.RetrieveScreenPointAsync(It.IsAny<MapAnchor>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(new ScreenPoint(X: 200, Y: 150));
        }

        [Fact]
        public void ShouldShowTitleAndTextAbovePlace()
        {
            // given
            var coordinate = new Coordinate();
            PopupComponent popupComponent = CreatePopupComponent();

            // when
            popupComponent.Coordinate = coordinate;
            popupComponent.Title = "Pickup";
            popupComponent.Text = "Broad Street";
            popupComponent.Distance = 20;

            // then
            popupComponent.FindByName<Label>("TitleLabel").Text.Should().Be("Pickup");
            popupComponent.FindByName<Label>("BodyLabel").Text.Should().Be("Broad Street");
            popupComponent.IsVisible.Should().BeTrue();
            popupComponent.TranslationX.Should().Be(150);
            popupComponent.TranslationY.Should().Be(70);
            VerifyAnchorUsed(mapAnchor => mapAnchor.Coordinate == coordinate);
        }

        [Fact]
        public void ShouldFollowMarker()
        {
            // given
            PopupComponent popupComponent = CreatePopupComponent();

            // when
            popupComponent.MarkerId = "car-1";

            // then
            VerifyAnchorUsed(mapAnchor => mapAnchor.FeatureId == "car-1" && mapAnchor.SourceId == "markers");
        }

        [Fact]
        public void ShouldShowOwnContentAndColors()
        {
            // given
            var ownContent = new Label();
            PopupComponent popupComponent = CreatePopupComponent();

            // when
            popupComponent.PopupContent = ownContent;
            popupComponent.FrameColor = Colors.Black;
            popupComponent.TextColor = Colors.Yellow;

            // then
            popupComponent.FindByName<ContentView>("CustomContent").Content.Should().BeSameAs(ownContent);
            popupComponent.FindByName<View>("SimpleContent").IsVisible.Should().BeFalse();
            popupComponent.FindByName<Border>("PopupFrame").BackgroundColor.Should().Be(Colors.Black);
            popupComponent.FindByName<Button>("CloseButton").TextColor.Should().Be(Colors.Yellow);

            popupComponent.FindByName<Shape>("Arrow").Fill.Should().BeOfType<SolidColorBrush>()
                .Which.Color.Should().Be(Colors.Black);
        }

        [Fact]
        public void ShouldShowOwnContentWithoutFrame()
        {
            // given
            PopupComponent popupComponent = CreatePopupComponent();

            // when
            popupComponent.HasFrame = false;
            popupComponent.HasCloseButton = false;

            // then
            Border frame = popupComponent.FindByName<Border>("PopupFrame");
            frame.BackgroundColor.Should().Be(Colors.Transparent);
            frame.Padding.IsEmpty.Should().BeTrue();
            popupComponent.FindByName<Shape>("Arrow").IsVisible.Should().BeFalse();
            popupComponent.FindByName<Button>("CloseButton").IsVisible.Should().BeFalse();
        }

        [Fact]
        public void ShouldCloseAndOpenAgain()
        {
            // given
            PopupComponent popupComponent = CreatePopupComponent();
            popupComponent.MarkerId = "car-1";

            // when
            popupComponent.FindByName<Button>("CloseButton").SendClicked();
            bool wasOpen = popupComponent.IsOpen;
            bool wasVisible = popupComponent.IsVisible;
            popupComponent.IsOpen = true;

            // then
            wasOpen.Should().BeFalse();
            wasVisible.Should().BeFalse();
            popupComponent.IsVisible.Should().BeTrue();
        }

        [Fact]
        public void ShouldHideWithoutPlaceOrMarker()
        {
            // given . when
            PopupComponent popupComponent = CreatePopupComponent();

            // then
            popupComponent.IsVisible.Should().BeFalse();
        }

        [Fact]
        public void ShouldTellScreenReadersWhatButtonDoes()
        {
            // given
            PopupComponent popupComponent = CreatePopupComponent();

            // when
            popupComponent.CloseText = "Close pickup";

            // then
            Button closeButton = popupComponent.FindByName<Button>("CloseButton");
            SemanticProperties.GetDescription(closeButton).Should().Be("Close pickup");
        }

        private PopupComponent CreatePopupComponent()
        {
            var popupComponent = new PopupComponent();
            popupComponent.Frame = new Rect(x: 0, y: 0, width: 100, height: 60);
            popupComponent.Renderer = this.mapRendererMock.Object;

            return popupComponent;
        }

        private void VerifyAnchorUsed(Expression<Func<MapAnchor, bool>> anchorExpression)
        {
            this.mapRendererMock.Verify(renderer =>
                renderer.RetrieveScreenPointAsync(It.Is(anchorExpression), It.IsAny<CancellationToken>()),
                    Times.AtLeastOnce);
        }
    }
}
