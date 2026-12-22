// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Geometries;

namespace TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes
{
    internal class SceneFeature
    {
        public string LayerId { get; set; }
        public string FeatureId { get; set; }
        public Coordinate Coordinate { get; set; }
    }
}
