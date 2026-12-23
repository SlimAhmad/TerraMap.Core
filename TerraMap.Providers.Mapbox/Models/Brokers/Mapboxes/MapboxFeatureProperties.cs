// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes
{
    internal class MapboxFeatureProperties
    {
        public string Name { get; set; }
        public string FullAddress { get; set; }
        public List<string> PoiCategory { get; set; }
        public MapboxPosition Coordinates { get; set; }
        public double[] Bbox { get; set; }
        public MapboxFeatureContext Context { get; set; }
    }
}
