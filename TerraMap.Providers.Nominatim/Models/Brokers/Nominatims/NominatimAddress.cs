// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Providers.Nominatim.Models.Brokers.Nominatims
{
    internal class NominatimAddress
    {
        public string HouseNumber { get; set; }
        public string Road { get; set; }
        public string Pedestrian { get; set; }
        public string City { get; set; }
        public string Town { get; set; }
        public string Village { get; set; }
        public string Municipality { get; set; }
        public string Hamlet { get; set; }
        public string State { get; set; }
        public string Region { get; set; }
        public string Postcode { get; set; }
        public string Country { get; set; }
        public string CountryCode { get; set; }
    }
}
