// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Markers.Models.Configurations;
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements;

namespace TerraMap.Markers.Brokers.MarkerMovements
{
    internal class MarkerMovementBroker : IMarkerMovementBroker
    {
        private readonly MarkerConfiguration markerConfiguration;

        private readonly ConcurrentDictionary<string, MarkerMovement> markerMovements =
            new ConcurrentDictionary<string, MarkerMovement>();

        public MarkerMovementBroker(MarkerConfiguration markerConfiguration) =>
            this.markerConfiguration = markerConfiguration;

        public async ValueTask<TimeSpan> GetMovementDurationAsync() =>
            this.markerConfiguration.MovementDuration;

        public async ValueTask InsertOrUpdateMarkerMovementAsync(MarkerMovement markerMovement) =>
            this.markerMovements[markerMovement.Marker.Id] = markerMovement;

        public async ValueTask<List<MarkerMovement>> SelectAllMarkerMovementsAsync() =>
            [.. this.markerMovements.Values];

        public async ValueTask<MarkerMovement> SelectMarkerMovementByIdAsync(string markerId) =>
            this.markerMovements.GetValueOrDefault(markerId);

        public async ValueTask DeleteMarkerMovementByIdAsync(string markerId) =>
            this.markerMovements.TryRemove(markerId, out _);
    }
}
