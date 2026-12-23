// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.MarkerMovements
{
    public partial class MarkerMovementServiceTests
    {
        [Fact]
        public async Task ShouldAddMarkersWithoutMovingThemAsync()
        {
            // given
            MarkerAnnotation inputMarker = CreateRandomMarker();
            MarkerMovement actualMarkerMovement = null;
            SetupMovementDuration();
            SetupCurrentDate(currentDate);

            this.markerMovementBrokerMock.Setup(broker =>
                broker.InsertOrUpdateMarkerMovementAsync(It.IsAny<MarkerMovement>()))
                    .Callback((MarkerMovement markerMovement) => actualMarkerMovement = markerMovement);

            // when
            MarkerFrame actualMarkerFrame = await this.markerMovementService.AddOrModifyMarkersAsync(
                [inputMarker],
                TestContext.Current.CancellationToken);

            // then
            actualMarkerFrame.IsMoving.Should().BeFalse();
            actualMarkerFrame.MovementDuration.Should().Be(movementDuration);
            actualMarkerFrame.Markers.Should().BeEquivalentTo([inputMarker]);
            actualMarkerMovement.Marker.Should().NotBeSameAs(inputMarker);
            actualMarkerMovement.Marker.Coordinate.Should().NotBeSameAs(inputMarker.Coordinate);
            actualMarkerMovement.DirectionCoordinate.Should().NotBeSameAs(inputMarker.Coordinate);
            VerifyMarkersAreModified(inputMarker.Id);
            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null, 90)]
        [InlineData(45.0, 45)]
        public async Task ShouldMoveMarkerFromWhereItIsNowAsync(double? inputRotation, double expectedRotation)
        {
            // given
            MarkerAnnotation inputMarker = CreateRandomMarker();
            inputMarker.Coordinate = CreateCoordinate(latitude: 0, longitude: 0.04);
            inputMarker.Rotation = inputRotation;
            MarkerMovement markerMovement = CreateMarkerMovement(inputMarker.Id);
            SetupMovementDuration();
            SetupCurrentDate(currentDate);
            SetupMarkerMovement(markerMovement);

            // when
            MarkerFrame actualMarkerFrame = await this.markerMovementService.AddOrModifyMarkersAsync(
                [inputMarker],
                TestContext.Current.CancellationToken);

            // then
            actualMarkerFrame.IsMoving.Should().BeTrue();
            actualMarkerFrame.Markers.Single().Rotation.Should().BeApproximately(expectedRotation, precision: 0.001);

            this.markerMovementBrokerMock.Verify(broker =>
                broker.InsertOrUpdateMarkerMovementAsync(It.Is<MarkerMovement>(movement =>
                    Math.Abs(movement.StartCoordinate.Longitude - 0.01) < 0.000001
                    && movement.StartRotation == 90
                    && movement.DirectionCoordinate.Longitude == 0.04
                    && movement.StartDate == currentDate
                    && movement.Duration == movementDuration)),
                        Times.Once);

            VerifyMarkersAreModified(inputMarker.Id);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldNotTurnMarkerThatHardlyMovesAsync()
        {
            // given
            MarkerAnnotation inputMarker = CreateRandomMarker();
            inputMarker.Coordinate = CreateCoordinate(latitude: 0.00001, longitude: 0.02);
            inputMarker.Rotation = null;
            MarkerMovement markerMovement = CreateMarkerMovement(inputMarker.Id);
            SetupMovementDuration();
            SetupCurrentDate(currentDate);
            SetupMarkerMovement(markerMovement);

            // when
            MarkerFrame actualMarkerFrame = await this.markerMovementService.AddOrModifyMarkersAsync(
                [inputMarker],
                TestContext.Current.CancellationToken);

            // then
            actualMarkerFrame.Markers.Single().Rotation.Should().Be(markerMovement.Marker.Rotation);

            this.markerMovementBrokerMock.Verify(broker =>
                broker.InsertOrUpdateMarkerMovementAsync(It.Is<MarkerMovement>(movement =>
                    movement.DirectionCoordinate == markerMovement.DirectionCoordinate)),
                        Times.Once);

            VerifyMarkersAreModified(inputMarker.Id);
            VerifyNoOtherCalls();
        }

        /// <summary>
        /// Creates a movement to the east that is half done.
        /// </summary>
        private static MarkerMovement CreateMarkerMovement(string markerId)
        {
            MarkerAnnotation marker = CreateRandomMarker();
            marker.Id = markerId;
            marker.Coordinate = CreateCoordinate(latitude: 0, longitude: 0.02);
            marker.Rotation = 90;

            return new MarkerMovement
            {
                Marker = marker,
                StartCoordinate = CreateCoordinate(latitude: 0, longitude: 0),
                StartRotation = 0,
                DirectionCoordinate = marker.Coordinate,
                StartDate = currentDate.AddSeconds(-1),
                Duration = TimeSpan.FromSeconds(2)
            };
        }

        private void SetupMovementDuration()
        {
            this.markerMovementBrokerMock.Setup(broker =>
                broker.GetMovementDurationAsync())
                    .ReturnsAsync(movementDuration);
        }

        private void SetupMarkerMovement(MarkerMovement markerMovement)
        {
            this.markerMovementBrokerMock.Setup(broker =>
                broker.SelectMarkerMovementByIdAsync(markerMovement.Marker.Id))
                    .ReturnsAsync(markerMovement);
        }

        private void VerifyMarkersAreModified(string markerId)
        {
            this.markerMovementBrokerMock.Verify(broker => broker.GetMovementDurationAsync(), Times.Once);
            this.dateTimeBrokerMock.Verify(broker => broker.GetCurrentDateTimeOffsetAsync(), Times.Once);

            this.markerMovementBrokerMock.Verify(broker =>
                broker.SelectMarkerMovementByIdAsync(markerId),
                    Times.Once);

            this.markerMovementBrokerMock.Verify(broker =>
                broker.InsertOrUpdateMarkerMovementAsync(It.IsAny<MarkerMovement>()),
                    Times.Once);
        }
    }
}
