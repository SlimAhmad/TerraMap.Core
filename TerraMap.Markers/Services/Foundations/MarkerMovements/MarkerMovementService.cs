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
            throw new NotImplementedException();

        public ValueTask<MarkerFrame> RetrieveCurrentMarkerFrameAsync(
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask RemoveMarkerByIdAsync(
            string markerId,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
