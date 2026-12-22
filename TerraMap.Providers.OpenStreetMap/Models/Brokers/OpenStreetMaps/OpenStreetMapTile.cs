// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;

namespace TerraMap.Providers.OpenStreetMap.Models.Brokers.OpenStreetMaps
{
    /// <summary>
    /// Represents a tile as the server sent it, with its cache headers.
    /// </summary>
    internal class OpenStreetMapTile
    {
        public byte[] Content { get; set; }
        public string ContentType { get; set; }
        public string EntityTag { get; set; }
        public bool IsCachingForbidden { get; set; }
        public TimeSpan? MaximumAge { get; set; }
        public TimeSpan? Age { get; set; }
        public DateTimeOffset? ExpiresDate { get; set; }
    }
}
