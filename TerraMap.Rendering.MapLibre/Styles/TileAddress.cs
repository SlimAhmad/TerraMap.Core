// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Globalization;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.MapLibre.Styles
{
    /// <summary>
    /// Names the tiles that MapLibre asks TerraMap for, instead of a server.
    /// </summary>
    internal static class TileAddress
    {
        internal const string Prefix = "terramap://tiles/";

        internal static string CreateTemplate(string mapSourceId) =>
            throw new System.NotImplementedException();

        internal static SceneTileRequest Parse(string address) =>
            throw new System.NotImplementedException();
    }
}
