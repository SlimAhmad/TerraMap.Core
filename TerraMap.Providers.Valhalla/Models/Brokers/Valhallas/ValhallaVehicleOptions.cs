// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Providers.Valhalla.Models.Brokers.Valhallas
{
    internal class ValhallaVehicleOptions
    {
        public double? Height { get; set; }
        public double? Width { get; set; }
        public double? Length { get; set; }
        public double? Weight { get; set; }
        public double? AxleLoad { get; set; }
        public bool? Hazmat { get; set; }
    }
}
