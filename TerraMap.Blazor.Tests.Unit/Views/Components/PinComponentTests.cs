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
using TerraMap.Abstractions.Renderers;
using TerraMap.Blazor.Models.Renderers;
using TerraMap.Blazor.Views.Components;

namespace TerraMap.Blazor.Tests.Unit.Views.Components
{
    public class PinComponentTests : BunitContext
    {
        private static readonly Coordinate firstCoordinate = new Coordinate { Latitude = 6.5, Longitude = 3.4 };
        private static readonly Coordinate secondCoordinate = new Coordinate { Latitude = 9, Longitude = 7.5 };
        private readonly Mock<IWebMapRenderer> webMapRendererMock;
        private readonly List<WebMapOverlay> webMapOverlays;
        private readonly List<Coordinate> changedCoordinates;
        private readonly List<Coordinate> chosenCoordinates;

        public PinComponentTests()
        {
            this.webMapRendererMock = new Mock<IWebMapRenderer>();
            this.webMapOverlays = [];
            this.changedCoordinates = [];
            this.chosenCoordinates = [];

            this.webMapRendererMock.Setup(renderer =>
                renderer.AddOrUpdateOverlayAsync(It.IsAny<WebMapOverlay>(), It.IsAny<CancellationToken>()))
                    .Callback((WebMapOverlay webMapOverlay, CancellationToken _) =>
                        this.webMapOverlays.Add(webMapOverlay));
        }

        [Fact]
        public void ShouldShowPinThatUserCanMove()
        {
            // given . when
            IRenderedComponent<PinComponent> renderedPinComponent = RenderPinComponent(parameters => parameters
                .Add(pinComponent => pinComponent.Coordinate, firstCoordinate)
                .Add(pinComponent => pinComponent.Label, "Pickup point"));

            // then
            IElement pin = renderedPinComponent.Find(".terramap-pin");
            pin.GetAttribute("aria-label").Should().Be("Pickup point");
            pin.GetAttribute("tabindex").Should().Be("0");
            renderedPinComponent.FindAll("svg").Should().ContainSingle();
            this.webMapOverlays.Single().IsDraggable.Should().BeTrue();
            this.webMapOverlays.Single().Anchor.Coordinate.Should().BeEquivalentTo(firstCoordinate);
        }

        [Fact]
        public void ShouldShowOwnPinThatStays()
        {
            // given . when
            IRenderedComponent<PinComponent> renderedPinComponent = RenderPinComponent(parameters => parameters
                .Add(pinComponent => pinComponent.Coordinate, firstCoordinate)
                .Add(pinComponent => pinComponent.IsDraggable, false)
                .AddChildContent("<b>Shop</b>"));

            // then
            renderedPinComponent.Find(".terramap-pin b").TextContent.Should().Be("Shop");
            renderedPinComponent.Find(".terramap-pin").HasAttribute("tabindex").Should().BeFalse();
            renderedPinComponent.FindAll("svg").Should().BeEmpty();
            this.webMapOverlays.Single().IsDraggable.Should().BeFalse();
        }

        [Fact]
        public void ShouldReportChosenPlaceOnlyWhenUserLetsGo()
        {
            // given
            RenderPinComponent(parameters => parameters
                .Add(pinComponent => pinComponent.Coordinate, firstCoordinate));

            string id = this.webMapOverlays.Single().Id;
            var passedCoordinate = new Coordinate { Latitude = 7, Longitude = 4 };

            // when
            RaiseMove(new WebMapOverlayMovedEventArgs(id, passedCoordinate, isFinished: false));
            RaiseMove(new WebMapOverlayMovedEventArgs(id, secondCoordinate, isFinished: true));

            // then
            this.changedCoordinates.Should().Equal(passedCoordinate, secondCoordinate);
            this.chosenCoordinates.Should().Equal(secondCoordinate);
            this.webMapOverlays.Last().Anchor.Coordinate.Should().BeEquivalentTo(secondCoordinate);
        }

        [Fact]
        public void ShouldAppearWhereUserTapsMap()
        {
            // given
            IRenderedComponent<PinComponent> renderedPinComponent = RenderPinComponent(parameters => parameters
                .Add(pinComponent => pinComponent.IsMovedByTap, true));

            int earlyPinCount = renderedPinComponent.FindAll(".terramap-pin").Count;

            // when
            RaiseTap(secondCoordinate);

            // then
            earlyPinCount.Should().Be(0);
            renderedPinComponent.FindAll(".terramap-pin").Should().ContainSingle();
            this.changedCoordinates.Should().Equal(secondCoordinate);
            this.chosenCoordinates.Should().Equal(secondCoordinate);
            this.webMapOverlays.Single().Anchor.Coordinate.Should().BeEquivalentTo(secondCoordinate);
        }

        [Fact]
        public void ShouldIgnoreTapsUnlessTheyMovePin()
        {
            // given
            RenderPinComponent(parameters => parameters
                .Add(pinComponent => pinComponent.Coordinate, firstCoordinate));

            // when
            RaiseTap(secondCoordinate);

            // then
            this.changedCoordinates.Should().BeEmpty();
            this.webMapOverlays.Should().ContainSingle();
        }

        [Fact]
        public void ShouldStopListeningToTapsWhenDisposed()
        {
            // given
            IRenderedComponent<PinComponent> renderedPinComponent = RenderPinComponent(parameters => parameters
                .Add(pinComponent => pinComponent.IsMovedByTap, true));

            // when
            renderedPinComponent.Instance.Dispose();

            // then
            this.webMapRendererMock.VerifyRemove(
                renderer => renderer.MapTapped -= It.IsAny<EventHandler<MapTappedEventArgs>>(),
                Times.Once);
        }

        private IRenderedComponent<PinComponent> RenderPinComponent(
            Action<ComponentParameterCollectionBuilder<PinComponent>> addParameters)
        {
            return Render<PinComponent>(parameters =>
            {
                parameters
                    .AddCascadingValue(this.webMapRendererMock.Object)
                    .Add(pinComponent => pinComponent.CoordinateChanged, this.changedCoordinates.Add)
                    .Add(pinComponent => pinComponent.Chosen, this.chosenCoordinates.Add);

                addParameters(parameters);
            });
        }

        private void RaiseMove(WebMapOverlayMovedEventArgs arguments) =>
            this.webMapRendererMock.Raise(renderer => renderer.OverlayMoved += null, arguments);

        private void RaiseTap(Coordinate coordinate)
        {
            this.webMapRendererMock.Raise(
                renderer => renderer.MapTapped += null,
                new MapTappedEventArgs(new ScreenPoint(X: 1, Y: 2), coordinate));
        }
    }
}
