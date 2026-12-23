// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements;

namespace TerraMap.Markers.Brokers.MarkerMovements
{
    internal interface IMarkerMovementBroker
    {
        ValueTask<TimeSpan> GetMovementDurationAsync();
        ValueTask InsertOrUpdateMarkerMovementAsync(MarkerMovement markerMovement);
        ValueTask<List<MarkerMovement>> SelectAllMarkerMovementsAsync();
        ValueTask<MarkerMovement> SelectMarkerMovementByIdAsync(string markerId);
        ValueTask DeleteMarkerMovementByIdAsync(string markerId);
    }
}
