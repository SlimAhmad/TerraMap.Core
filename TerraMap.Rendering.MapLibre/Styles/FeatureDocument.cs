// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;

namespace TerraMap.Rendering.MapLibre.Styles
{
    /// <summary>
    /// Writes and reads features as GeoJSON.
    /// </summary>
    internal static class FeatureDocument
    {
        private const string IdProperty = "terramap:id";

        internal static string Create(List<MapFeature> mapFeatures) =>
            throw new System.NotImplementedException();

        internal static string GetFeatureId(string feature) =>
            throw new System.NotImplementedException();
    }
}
