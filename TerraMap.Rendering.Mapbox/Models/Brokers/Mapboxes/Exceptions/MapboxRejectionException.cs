// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;

namespace TerraMap.Rendering.Mapbox.Models.Brokers.Mapboxes.Exceptions
{
    /// <summary>
    /// Thrown by the platform's broker when the Mapbox SDK refuses a change, for example an invalid layer.
    /// </summary>
    internal class MapboxRejectionException : Exception
    {
        public MapboxRejectionException(string message)
            : base(message)
        { }
    }
}
