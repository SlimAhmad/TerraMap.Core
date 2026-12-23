// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Components;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Blazor.Models.Renderers;
using TerraMap.Blazor.Views.Bases;

namespace TerraMap.Blazor.Tests.Unit.Views.Bases
{
    public class OverlayBaseTests : BunitContext
    {
        private readonly Mock<IWebMapRenderer> webMapRendererMock;
        private readonly List<WebMapOverlay> webMapOverlays;
        private readonly List<string> removedOverlayIds;

        public OverlayBaseTests()
        {
            this.webMapRendererMock = new Mock<IWebMapRenderer>();
            this.webMapOverlays = [];
            this.removedOverlayIds = [];

            this.webMapRendererMock.Setup(renderer =>
                renderer.AddOrUpdateOverlayAsync(It.IsAny<WebMapOverlay>(), It.IsAny<CancellationToken>()))
                    .Callback((WebMapOverlay webMapOverlay, CancellationToken _) =>
                        this.webMapOverlays.Add(webMapOverlay));

            this.webMapRendererMock.Setup(renderer =>
                renderer.RemoveOverlayByIdAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                    .Callback((string id, CancellationToken _) => this.removedOverlayIds.Add(id));
        }

        [Fact]
        public void ShouldPlaceContentOnlyWhenItsPlaceChanges()
        {
            // given
            MapAnchor firstAnchor = CreateMapAnchor(latitude: 6.5);
            MapAnchor sameAnchor = CreateMapAnchor(latitude: 6.5);
            MapAnchor secondAnchor = CreateMapAnchor(latitude: 9);
            IRenderedComponent<OverlayBase> renderedOverlayBase = RenderOverlayBase(firstAnchor);

            // when
            SetAnchor(renderedOverlayBase, sameAnchor);
            SetAnchor(renderedOverlayBase, secondAnchor);

            // then
            renderedOverlayBase.Find(".terramap-overlay b").TextContent.Should().Be("Car");
            this.webMapOverlays.Select(overlay => overlay.Id).Distinct().Should().ContainSingle();
            this.webMapOverlays.Should().OnlyContain(overlay => overlay.Element.Id != null);

            this.webMapOverlays.Select(overlay => overlay.Anchor).Should()
                .BeEquivalentTo([firstAnchor, secondAnchor], options => options.WithStrictOrdering());
        }

        [Fact]
        public void ShouldFollowFeature()
        {
            // given
            var inputAnchor = new MapAnchor { SourceId = "markers", FeatureId = "car" };

            // when
            RenderOverlayBase(inputAnchor);

            // then
            this.webMapOverlays.Should().ContainSingle().Which.Anchor.Should().BeEquivalentTo(inputAnchor);
        }

        [Fact]
        public void ShouldWaitForMap()
        {
            // given
            IRenderedComponent<CascadingValue<IWebMapRenderer>> renderedRenderer =
                Render<CascadingValue<IWebMapRenderer>>(parameters => SetRenderer(parameters, webMapRenderer: null));

            int earlyOverlayCount = this.webMapOverlays.Count;

            // when
            renderedRenderer.Render(parameters => SetRenderer(parameters, this.webMapRendererMock.Object));

            // then
            earlyOverlayCount.Should().Be(0);
            this.webMapOverlays.Should().ContainSingle();

            static void SetRenderer(
                ComponentParameterCollectionBuilder<CascadingValue<IWebMapRenderer>> parameters,
                IWebMapRenderer webMapRenderer)
            {
                parameters
                    .Add(cascadingValue => cascadingValue.Value, webMapRenderer)
                    .AddChildContent<OverlayBase>(overlayParameters => overlayParameters
                        .Add(overlayBase => overlayBase.Anchor, CreateMapAnchor(latitude: 6.5)));
            }
        }

        [Fact]
        public void ShouldTakeContentOffWithoutPlace()
        {
            // given
            IRenderedComponent<OverlayBase> renderedOverlayBase =
                RenderOverlayBase(CreateMapAnchor(latitude: 6.5));

            // when
            SetAnchor(renderedOverlayBase, mapAnchor: null);

            // then
            renderedOverlayBase.FindAll(".terramap-overlay").Should().BeEmpty();
            this.removedOverlayIds.Should().Equal(this.webMapOverlays.Single().Id);
        }

        [Fact]
        public async Task ShouldTakeContentOffOnceWhenDisposedAsync()
        {
            // given
            IRenderedComponent<OverlayBase> renderedOverlayBase =
                RenderOverlayBase(CreateMapAnchor(latitude: 6.5));

            // when
            await renderedOverlayBase.Instance.DisposeAsync();
            await renderedOverlayBase.Instance.DisposeAsync();

            // then
            this.removedOverlayIds.Should().Equal(this.webMapOverlays.Single().Id);

            this.webMapRendererMock.VerifyRemove(
                renderer => renderer.OverlayMoved -= It.IsAny<EventHandler<WebMapOverlayMovedEventArgs>>(),
                Times.Once);
        }

        [Fact]
        public void ShouldReportOwnMovesAndGoBackIfAnchorStays()
        {
            // given
            MapAnchor inputAnchor = CreateMapAnchor(latitude: 6.5);
            var actualArguments = new List<WebMapOverlayMovedEventArgs>();

            RenderOverlayBase(inputAnchor, parameters => parameters
                .Add(overlayBase => overlayBase.IsDraggable, true)
                .Add(overlayBase => overlayBase.Moved, arguments => actualArguments.Add(arguments)));

            string id = this.webMapOverlays.Single().Id;
            var movingArguments = new WebMapOverlayMovedEventArgs(id, new Coordinate(), isFinished: false);
            var finishedArguments = new WebMapOverlayMovedEventArgs(id, new Coordinate(), isFinished: true);

            var otherArguments =
                new WebMapOverlayMovedEventArgs(overlayId: "other", new Coordinate(), isFinished: true);

            // when
            RaiseMove(otherArguments);
            RaiseMove(movingArguments);
            int overlayCountWhileMoving = this.webMapOverlays.Count;
            RaiseMove(finishedArguments);

            // then
            actualArguments.Should().Equal(movingArguments, finishedArguments);
            overlayCountWhileMoving.Should().Be(1);
            this.webMapOverlays.Should().HaveCount(2);
            this.webMapOverlays.Should().OnlyContain(overlay => overlay.IsDraggable);
            this.webMapOverlays.Last().Anchor.Should().BeEquivalentTo(inputAnchor);
        }

        private IRenderedComponent<OverlayBase> RenderOverlayBase(
            MapAnchor mapAnchor,
            Action<ComponentParameterCollectionBuilder<OverlayBase>> addParameters = null)
        {
            return Render<OverlayBase>(parameters =>
            {
                parameters
                    .Add(overlayBase => overlayBase.Renderer, this.webMapRendererMock.Object)
                    .Add(overlayBase => overlayBase.Anchor, mapAnchor)
                    .AddChildContent("<b>Car</b>");

                addParameters?.Invoke(parameters);
            });
        }

        private static void SetAnchor(IRenderedComponent<OverlayBase> renderedOverlayBase, MapAnchor mapAnchor)
        {
            renderedOverlayBase.Render(parameters => parameters
                .Add(overlayBase => overlayBase.Anchor, mapAnchor));
        }

        private void RaiseMove(WebMapOverlayMovedEventArgs arguments) =>
            this.webMapRendererMock.Raise(renderer => renderer.OverlayMoved += null, arguments);

        private static MapAnchor CreateMapAnchor(double latitude)
        {
            var mapAnchor = new MapAnchor();
            mapAnchor.Coordinate = new Coordinate { Latitude = latitude, Longitude = 3.4 };

            return mapAnchor;
        }
    }
}
