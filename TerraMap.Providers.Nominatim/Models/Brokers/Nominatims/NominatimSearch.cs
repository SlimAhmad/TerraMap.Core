// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Providers.Nominatim.Models.Brokers.Nominatims
{
    internal class NominatimSearch
    {
        public string Query { get; set; }
        public string Layer { get; set; }
        public string ViewBox { get; set; }
        public bool IsBounded { get; set; }
        public string CountryCodes { get; set; }
        public string Language { get; set; }
        public int Limit { get; set; }
    }
}
