// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;

namespace TerraMap.Markers.Models.Services.Foundations.MarkerMovements
{
    internal class MarkerMovement
    {
        /// <summary>
        /// The marker at the end of the movement, with the rotation that it has there.
        /// </summary>
        public MarkerAnnotation Marker { get; set; }

        public Coordinate StartCoordinate { get; set; }
        public double StartRotation { get; set; }

        /// <summary>
        /// The position from which the direction of the next movement is measured.
        /// </summary>
        public Coordinate DirectionCoordinate { get; set; }

        public DateTimeOffset StartDate { get; set; }
        public TimeSpan Duration { get; set; }
    }
}
