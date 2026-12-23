// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Rendering.Mapbox.Models.Brokers.Mapboxes.Exceptions
{
    /// <summary>
    /// Thrown by the platform's broker when the Mapbox SDK fails while the device has no internet.
    /// </summary>
    internal class MapboxConnectionException : MapboxException
    {
        public MapboxConnectionException(string message)
            : base(message)
        { }
    }
}
