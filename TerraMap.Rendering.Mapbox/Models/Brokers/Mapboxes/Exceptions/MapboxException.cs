// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;

namespace TerraMap.Rendering.Mapbox.Models.Brokers.Mapboxes.Exceptions
{
    /// <summary>
    /// Thrown by the platform's broker when the Mapbox SDK fails.
    /// </summary>
    internal class MapboxException : Exception
    {
        public MapboxException(string message)
            : base(message)
        { }
    }
}
