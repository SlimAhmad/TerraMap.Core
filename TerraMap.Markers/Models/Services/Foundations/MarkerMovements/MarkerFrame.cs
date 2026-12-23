// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using TerraMap.Abstractions.Annotations;

namespace TerraMap.Markers.Models.Services.Foundations.MarkerMovements
{
    /// <summary>
    /// Represents markers at one moment.
    /// </summary>
    internal class MarkerFrame
    {
        public List<MarkerAnnotation> Markers { get; set; }
        public TimeSpan MovementDuration { get; set; }
        public bool IsMoving { get; set; }
    }
}
