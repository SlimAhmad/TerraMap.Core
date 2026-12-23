// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Markers.Brokers.DateTimes;
using TerraMap.Markers.Brokers.Geometries;
using TerraMap.Markers.Brokers.Loggings;
using TerraMap.Markers.Brokers.MarkerMovements;
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements;

namespace TerraMap.Markers.Services.Foundations.MarkerMovements
{
    internal partial class MarkerMovementService : IMarkerMovementService
    {
        /// <summary>
        /// The positions of a vehicle that stands still differ by a few meters, which must not turn it.
        /// </summary>
        private const double MinimumTurnDistanceInMeters = 5;

        private readonly IMarkerMovementBroker markerMovementBroker;
        private readonly IGeometryBroker geometryBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public MarkerMovementService(
            IMarkerMovementBroker markerMovementBroker,
            IGeometryBroker geometryBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.markerMovementBroker = markerMovementBroker;
            this.geometryBroker = geometryBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<MarkerFrame> AddOrModifyMarkersAsync(
            List<MarkerAnnotation> markers,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMarkersOnAddOrModify(markers);
            TimeSpan movementDuration = await this.markerMovementBroker.GetMovementDurationAsync();
            DateTimeOffset currentDate = await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

            var markerFrame = new MarkerFrame
            {
                Markers = new List<MarkerAnnotation>(),
                MovementDuration = movementDuration
            };

            foreach (MarkerAnnotation marker in markers)
            {
                MarkerMovement maybeMarkerMovement =
                    await this.markerMovementBroker.SelectMarkerMovementByIdAsync(marker.Id);

                MarkerMovement markerMovement = maybeMarkerMovement is null
                    ? CreateMarkerMovement(marker, currentDate)
                    : await ContinueMarkerMovementAsync(maybeMarkerMovement, marker, currentDate, movementDuration);

                await this.markerMovementBroker.InsertOrUpdateMarkerMovementAsync(markerMovement);
                markerFrame.Markers.Add(markerMovement.Marker);
                markerFrame.IsMoving |= markerMovement.Duration > TimeSpan.Zero;
            }

            return markerFrame;
        },
        cancellationToken);

        public ValueTask<MarkerFrame> RetrieveCurrentMarkerFrameAsync(
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            DateTimeOffset currentDate = await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

            List<MarkerMovement> markerMovements =
                await this.markerMovementBroker.SelectAllMarkerMovementsAsync();

            var markerFrame = new MarkerFrame();
            markerFrame.Markers = new List<MarkerAnnotation>();

            foreach (MarkerMovement markerMovement in markerMovements)
            {
                markerFrame.Markers.Add(await GetCurrentMarkerAsync(markerMovement, currentDate));
                markerFrame.IsMoving |= GetFraction(markerMovement, currentDate) < 1;
            }

            return markerFrame;
        },
        cancellationToken);

        public ValueTask RemoveMarkerByIdAsync(
            string markerId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMarkerId(markerId);
            await this.markerMovementBroker.DeleteMarkerMovementByIdAsync(markerId);
        },
        cancellationToken);

        private static MarkerMovement CreateMarkerMovement(MarkerAnnotation marker, DateTimeOffset currentDate)
        {
            double rotation = marker.Rotation ?? 0;
            MarkerAnnotation endMarker = CopyMarker(marker, marker.Coordinate, rotation);

            return new MarkerMovement
            {
                Marker = endMarker,
                StartCoordinate = endMarker.Coordinate,
                StartRotation = rotation,
                DirectionCoordinate = endMarker.Coordinate,
                StartDate = currentDate
            };
        }

        private async ValueTask<MarkerMovement> ContinueMarkerMovementAsync(
            MarkerMovement previousMarkerMovement,
            MarkerAnnotation marker,
            DateTimeOffset currentDate,
            TimeSpan movementDuration)
        {
            MarkerAnnotation currentMarker = await GetCurrentMarkerAsync(previousMarkerMovement, currentDate);

            double distance = await this.geometryBroker.GetDistanceInMetersAsync(
                previousMarkerMovement.DirectionCoordinate,
                marker.Coordinate);

            bool hasDirection = distance >= MinimumTurnDistanceInMeters;

            double direction = hasDirection
                ? await this.geometryBroker.GetBearingAsync(
                    previousMarkerMovement.DirectionCoordinate,
                    marker.Coordinate)
                : previousMarkerMovement.Marker.Rotation.Value;

            MarkerAnnotation endMarker =
                CopyMarker(marker, marker.Coordinate, marker.Rotation ?? direction);

            return new MarkerMovement
            {
                Marker = endMarker,
                StartCoordinate = currentMarker.Coordinate,
                StartRotation = currentMarker.Rotation.Value,

                DirectionCoordinate = hasDirection
                    ? endMarker.Coordinate
                    : previousMarkerMovement.DirectionCoordinate,

                StartDate = currentDate,
                Duration = movementDuration
            };
        }

        private async ValueTask<MarkerAnnotation> GetCurrentMarkerAsync(
            MarkerMovement markerMovement,
            DateTimeOffset currentDate)
        {
            double fraction = GetFraction(markerMovement, currentDate);

            if (fraction >= 1)
            {
                return markerMovement.Marker;
            }

            Coordinate coordinate = await this.geometryBroker.GetCoordinateAsync(
                markerMovement.StartCoordinate,
                markerMovement.Marker.Coordinate,
                fraction);

            double rotation = await this.geometryBroker.GetRotationAsync(
                markerMovement.StartRotation,
                markerMovement.Marker.Rotation.Value,
                fraction);

            return CopyMarker(markerMovement.Marker, coordinate, rotation);
        }

        private static double GetFraction(MarkerMovement markerMovement, DateTimeOffset currentDate)
        {
            TimeSpan movedDuration = currentDate - markerMovement.StartDate;

            return movedDuration >= markerMovement.Duration
                ? 1
                : Math.Max(0, movedDuration / markerMovement.Duration);
        }

        /// <summary>
        /// Copies the marker, because the app can change its own and pass it again.
        /// </summary>
        private static MarkerAnnotation CopyMarker(
            MarkerAnnotation marker,
            Coordinate coordinate,
            double rotation)
        {
            return new MarkerAnnotation
            {
                Id = marker.Id,

                Coordinate = new Coordinate
                {
                    Latitude = coordinate.Latitude,
                    Longitude = coordinate.Longitude
                },

                ImageId = marker.ImageId,
                Rotation = rotation,
                Label = marker.Label
            };
        }
    }
}
