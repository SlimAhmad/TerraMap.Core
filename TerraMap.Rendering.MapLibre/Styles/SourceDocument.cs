// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.MapLibre.Styles
{
    /// <summary>
    /// Writes and reads sources in the format of the MapLibre style specification.
    /// </summary>
    internal static partial class SourceDocument
    {
        internal static string Create(SceneSource sceneSource) =>
            throw new System.NotImplementedException();

        internal static List<string> GetAttributions(string sources, IEnumerable<string> excludedSourceIds) =>
            throw new System.NotImplementedException();
    }
}
