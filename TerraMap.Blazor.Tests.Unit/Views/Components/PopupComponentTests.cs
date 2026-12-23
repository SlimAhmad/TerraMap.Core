// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using AngleSharp.Dom;
using Bunit;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Blazor.Models.Renderers;
using TerraMap.Blazor.Views.Components;

namespace TerraMap.Blazor.Tests.Unit.Views.Components
{
    public class PopupComponentTests : BunitContext
    {
        private readonly Mock<IWebMapRenderer> webMapRendererMock;
        private readonly List<WebMapOverlay> webMapOverlays;

        public PopupComponentTests()
        {
            this.webMapRendererMock = new Mock<IWebMapRenderer>();
            this.webMapOverlays = [];

            this.webMapRendererMock.Setup(renderer =>
                renderer.AddOrUpdateOverlayAsync(It.IsAny<WebMapOverlay>(), It.IsAny<CancellationToken>()))
                    .Callback((WebMapOverlay webMapOverlay, CancellationToken _) =>
                        this.webMapOverlays.Add(webMapOverlay));
        }

        [Fact]
        public void ShouldShowTitleAndTextAtCoordinate()
        {
            // given
            var inputCoordinate = new Coordinate { Latitude = 6.5, Longitude = 3.4 };

            // when
            IRenderedComponent<PopupComponent> renderedPopupComponent = RenderPopupComponent(parameters =>
                parameters
                    .Add(popupComponent => popupComponent.Coordinate, inputCoordinate)
                    .Add(popupComponent => popupComponent.Title, "Your driver")
                    .Add(popupComponent => popupComponent.Text, "Two minutes away")
                    .Add(popupComponent => popupComponent.Distance, 24.5)
                    .Add(popupComponent => popupComponent.CssClass, "driver"));

            // then
            IElement popup = renderedPopupComponent.Find(".terramap-popup.terramap-popup-frame.driver");
            popup.GetAttribute("aria-label").Should().Be("Your driver");
            popup.GetAttribute("style").Should().Be("--terramap-popup-distance: 24.5px");
            renderedPopupComponent.Find(".terramap-popup-title").TextContent.Should().Be("Your driver");
            renderedPopupComponent.Find(".terramap-popup-text").TextContent.Should().Be("Two minutes away");
            this.webMapOverlays.Single().Anchor.Coordinate.Should().BeEquivalentTo(inputCoordinate);
            this.webMapOverlays.Single().IsDraggable.Should().BeFalse();
        }

        [Fact]
        public void ShouldFollowMarkerWithOwnContentOnly()
        {
            // given
            var expectedAnchor = new MapAnchor { SourceId = "markers", FeatureId = "car" };

            // when
            IRenderedComponent<PopupComponent> renderedPopupComponent = RenderPopupComponent(parameters =>
                parameters
                    .Add(popupComponent => popupComponent.MarkerId, "car")
                    .Add(popupComponent => popupComponent.Title, "Your driver")
                    .Add(popupComponent => popupComponent.HasFrame, false)
                    .Add(popupComponent => popupComponent.HasCloseButton, false)
                    .AddChildContent("<button>Call</button>"));

            // then
            renderedPopupComponent.FindAll("button").Should().ContainSingle()
                .Which.TextContent.Should().Be("Call");

            renderedPopupComponent.FindAll(".terramap-popup-title, .terramap-popup-frame").Should().BeEmpty();
            this.webMapOverlays.Single().Anchor.Should().BeEquivalentTo(expectedAnchor);
        }

        [Fact]
        public void ShouldCloseWhenUserPressesButton()
        {
            // given
            var actualChanges = new List<bool>();

            IRenderedComponent<PopupComponent> renderedPopupComponent = RenderPopupComponent(parameters =>
                parameters
                    .Add(popupComponent => popupComponent.MarkerId, "car")
                    .Add(popupComponent => popupComponent.CloseText, "Hide the driver")
                    .Add(popupComponent => popupComponent.IsOpenChanged, isOpen => actualChanges.Add(isOpen)));

            // when
            renderedPopupComponent.Find("button[aria-label='Hide the driver']").Click();

            // then
            actualChanges.Should().Equal(false);
            renderedPopupComponent.FindAll(".terramap-popup").Should().BeEmpty();
            string overlayId = this.webMapOverlays.Single().Id;

            this.webMapRendererMock.Verify(renderer =>
                renderer.RemoveOverlayByIdAsync(overlayId, It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        [Theory]
        [InlineData(false, "car")]
        [InlineData(true, null)]
        public void ShouldShowNothingIfClosedOrWithoutPlace(bool isOpen, string markerId)
        {
            // given . when
            IRenderedComponent<PopupComponent> renderedPopupComponent = RenderPopupComponent(parameters =>
                parameters
                    .Add(popupComponent => popupComponent.IsOpen, isOpen)
                    .Add(popupComponent => popupComponent.MarkerId, markerId));

            // then
            renderedPopupComponent.FindAll(".terramap-popup").Should().BeEmpty();
            this.webMapOverlays.Should().BeEmpty();
        }

        private IRenderedComponent<PopupComponent> RenderPopupComponent(
            Action<ComponentParameterCollectionBuilder<PopupComponent>> addParameters)
        {
            return Render<PopupComponent>(parameters =>
            {
                parameters.AddCascadingValue(this.webMapRendererMock.Object);
                addParameters(parameters);
            });
        }
    }
}
