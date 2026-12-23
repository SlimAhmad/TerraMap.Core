// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Rendering.MapLibre.Styles
{
    /// <summary>
    /// Lists the styles that Mapbox hosts for its customers.
    /// </summary>
    internal static class MapboxStyles
    {
        internal const string Scheme = "mapbox:";
        private const string OwnerUrl = "mapbox://styles/mapbox/";

        internal static List<MapStyle> CreateAll()
        {
            return
            [
                CreateMapStyle(id: "standard", name: "Streets", MapStyleType.Streets, isAdjustable: true),
                CreateMapStyle(id: "outdoors-v12", name: "Terrain", MapStyleType.Terrain),
                CreateMapStyle(id: "satellite-v9", name: "Satellite", MapStyleType.Satellite),
                CreateMapStyle(
                    id: "standard-satellite",
                    name: "Satellite streets",
                    MapStyleType.SatelliteStreets,
                    isAdjustable: true),

                CreateMapStyle(id: "light-v11", name: "Light", MapStyleType.Light),
                CreateMapStyle(id: "dark-v11", name: "Dark", MapStyleType.Dark)
            ];
        }

        private static MapStyle CreateMapStyle(
            string id,
            string name,
            MapStyleType mapStyleType,
            bool isAdjustable = false)
        {
            return new MapStyle
            {
                Id = id,
                Name = name,
                Type = mapStyleType,
                StyleUrl = OwnerUrl + id,
                IsAdjustable = isAdjustable
            };
        }
    }
}
