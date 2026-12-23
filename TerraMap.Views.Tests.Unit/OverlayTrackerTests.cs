// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Views.Models.Components;

namespace TerraMap.Views.Tests.Unit
{
    public class OverlayTrackerTests
    {
        private readonly Mock<IOverlayMapRenderer> mapRendererMock;
        private readonly List<OverlayMovedEventArgs> actualMoves;
        private readonly OverlayTracker overlayTracker;

        public OverlayTrackerTests()
        {
            this.mapRendererMock = new Mock<IOverlayMapRenderer>();
            this.actualMoves = new List<OverlayMovedEventArgs>();
            this.overlayTracker = new OverlayTracker(dispatchAction: action => action());
            this.overlayTracker.Moved += (_, arguments) => this.actualMoves.Add(arguments);

            this.mapRendererMock.Setup(renderer =>
                renderer.RetrieveCoordinateAsync(It.IsAny<ScreenPoint>(), It.IsAny<CancellationToken>()))
                    .Returns((ScreenPoint screenPoint, CancellationToken _) =>
                        ValueTask.FromResult(new Coordinate { Latitude = screenPoint.Y, Longitude = screenPoint.X }));
        }

        [Fact]
        public void ShouldShowPointOfAnchorAndFollowIt()
        {
            // given
            var mapAnchor = new MapAnchor();
            var firstPoint = new ScreenPoint(X: 10, Y: 20);
            var secondPoint = new ScreenPoint(X: 11, Y: 21);
            var actualPoints = new List<ScreenPoint?>();
            this.overlayTracker.PointChanged += (_, _) => actualPoints.Add(this.overlayTracker.Point);
            SetupPoint(mapAnchor, firstPoint);

            // when
            this.overlayTracker.UseRenderer(this.mapRendererMock.Object);
            this.overlayTracker.UseAnchor(mapAnchor);
            RaisePlacesMoved();
            SetupPoint(mapAnchor, secondPoint);
            RaisePlacesMoved();
            this.overlayTracker.UseAnchor(newMapAnchor: null);

            // then
            actualPoints.Should().Equal(firstPoint, secondPoint, null);
        }

        [Fact]
        public void ShouldKeepPointIfRendererFails()
        {
            // given
            ScreenPoint expectedPoint = StartTracker();

            this.mapRendererMock.Setup(renderer =>
                renderer.RetrieveScreenPointAsync(It.IsAny<MapAnchor>(), It.IsAny<CancellationToken>()))
                    .Throws(new InvalidOperationException());

            // when
            RaisePlacesMoved();

            // then
            this.overlayTracker.Point.Should().Be(expectedPoint);
        }

        [Fact]
        public void ShouldStopFollowingOldRenderer()
        {
            // given
            StartTracker();

            // when
            this.overlayTracker.UseRenderer(overlayMapRenderer: null);
            RaisePlacesMoved();

            // then
            this.overlayTracker.Point.Should().BeNull();

            this.mapRendererMock.Verify(renderer =>
                renderer.RetrieveScreenPointAsync(It.IsAny<MapAnchor>(), It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        [Fact]
        public void ShouldIgnoreAnswerForOldAnchorAndAskOnlyOnceMore()
        {
            // given
            var oldAnchor = new MapAnchor();
            var newAnchor = new MapAnchor();
            var newPoint = new ScreenPoint(X: 3, Y: 4);
            var oldPointSource = new TaskCompletionSource<ScreenPoint?>();
            var actualPoints = new List<ScreenPoint?>();
            this.overlayTracker.PointChanged += (_, _) => actualPoints.Add(this.overlayTracker.Point);
            SetupPoint(newAnchor, newPoint);

            this.mapRendererMock.Setup(renderer =>
                renderer.RetrieveScreenPointAsync(oldAnchor, It.IsAny<CancellationToken>()))
                    .Returns(new ValueTask<ScreenPoint?>(oldPointSource.Task));

            this.overlayTracker.UseRenderer(this.mapRendererMock.Object);
            this.overlayTracker.UseAnchor(oldAnchor);

            // when
            this.overlayTracker.UseAnchor(newAnchor);
            RaisePlacesMoved();
            RaisePlacesMoved();
            oldPointSource.SetResult(new ScreenPoint(X: 1, Y: 2));

            // then
            SpinWait.SpinUntil(() => this.overlayTracker.Point is not null, TimeSpan.FromSeconds(5));
            actualPoints.Should().Equal(newPoint);

            this.mapRendererMock.Verify(renderer =>
                renderer.RetrieveScreenPointAsync(newAnchor, It.IsAny<CancellationToken>()),
                    Times.Once);
        }

        [Fact]
        public async Task ShouldMoveWithPointerAsync()
        {
            // given
            StartTracker();

            // when
            this.overlayTracker.Press(new ScreenPoint(X: 105, Y: 90));
            await this.overlayTracker.MoveAsync(new ScreenPoint(X: 125, Y: 100));
            RaisePlacesMoved();
            ScreenPoint? movingPoint = this.overlayTracker.Point;
            await this.overlayTracker.ReleaseAsync();
            await this.overlayTracker.MoveAsync(new ScreenPoint(X: 300, Y: 300));

            // then
            movingPoint.Should().Be(new ScreenPoint(X: 120, Y: 110));
            this.actualMoves.Should().HaveCount(2);
            this.actualMoves[0].IsFinished.Should().BeFalse();
            this.actualMoves[1].IsFinished.Should().BeTrue();

            this.actualMoves.Should().AllSatisfy(move =>
                move.Coordinate.Should().BeEquivalentTo(new Coordinate { Latitude = 110, Longitude = 120 }));
        }

        [Fact]
        public async Task ShouldNotMoveIfPointerBarelyMovesAsync()
        {
            // given
            ScreenPoint expectedPoint = StartTracker();

            // when
            this.overlayTracker.Press(new ScreenPoint(X: 105, Y: 90));
            await this.overlayTracker.MoveAsync(new ScreenPoint(X: 107, Y: 91));
            await this.overlayTracker.ReleaseAsync();

            // then
            this.overlayTracker.Point.Should().Be(expectedPoint);
            this.actualMoves.Should().BeEmpty();
        }

        [Fact]
        public async Task ShouldReturnToPlaceWhenCanceledAsync()
        {
            // given
            ScreenPoint expectedPoint = StartTracker();
            this.overlayTracker.Press(new ScreenPoint(X: 105, Y: 90));
            await this.overlayTracker.MoveAsync(new ScreenPoint(X: 125, Y: 100));

            // when
            this.overlayTracker.Cancel();
            await this.overlayTracker.ReleaseAsync();

            // then
            this.overlayTracker.Point.Should().Be(expectedPoint);
            this.actualMoves.Should().ContainSingle().Which.IsFinished.Should().BeFalse();
        }

        [Fact]
        public async Task ShouldMoveByDistanceAsync()
        {
            // given
            StartTracker();

            // when
            await this.overlayTracker.MoveByAsync(deltaX: -10, deltaY: 0);

            // then
            this.overlayTracker.Point.Should().Be(new ScreenPoint(X: 90, Y: 100));
            OverlayMovedEventArgs actualMove = this.actualMoves.Should().ContainSingle().Subject;
            actualMove.IsFinished.Should().BeTrue();
            actualMove.Coordinate.Longitude.Should().Be(90);
        }

        [Fact]
        public async Task ShouldReturnToPlaceIfRendererCannotTellNewPlaceAsync()
        {
            // given
            ScreenPoint expectedPoint = StartTracker();

            this.mapRendererMock.Setup(renderer =>
                renderer.RetrieveCoordinateAsync(It.IsAny<ScreenPoint>(), It.IsAny<CancellationToken>()))
                    .Throws(new InvalidOperationException());

            // when
            await this.overlayTracker.MoveByAsync(deltaX: -10, deltaY: 0);

            // then
            this.overlayTracker.Point.Should().Be(expectedPoint);
            this.actualMoves.Should().BeEmpty();
        }

        private ScreenPoint StartTracker()
        {
            var mapAnchor = new MapAnchor();
            var screenPoint = new ScreenPoint(X: 100, Y: 100);
            SetupPoint(mapAnchor, screenPoint);
            this.overlayTracker.UseAnchor(mapAnchor);
            this.overlayTracker.UseRenderer(this.mapRendererMock.Object);

            return screenPoint;
        }

        private void SetupPoint(MapAnchor mapAnchor, ScreenPoint screenPoint)
        {
            this.mapRendererMock.Setup(renderer =>
                renderer.RetrieveScreenPointAsync(mapAnchor, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(screenPoint);
        }

        private void RaisePlacesMoved() =>
            this.mapRendererMock.Raise(renderer => renderer.PlacesMoved += null, EventArgs.Empty);
    }
}
