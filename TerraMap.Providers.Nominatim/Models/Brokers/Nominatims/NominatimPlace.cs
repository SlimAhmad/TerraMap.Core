// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Text.Json.Serialization;

namespace TerraMap.Providers.Nominatim.Models.Brokers.Nominatims
{
    internal class NominatimPlace
    {
        public double Lat { get; set; }
        public double Lon { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string Type { get; set; }
        public string DisplayName { get; set; }

        [JsonPropertyName("boundingbox")]
        public double[] BoundingBox { get; set; }

        public NominatimAddress Address { get; set; }
        public string Error { get; set; }
    }
}
