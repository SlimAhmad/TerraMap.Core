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
            Prefix + Uri.EscapeDataString(mapSourceId) + "/{z}/{x}/{y}";

        internal static SceneTileRequest Parse(string address)
        {
            string[] parts = address[Prefix.Length..].Split('/');

            return new SceneTileRequest
            {
                SourceId = Uri.UnescapeDataString(parts[0]),

                TileCoordinate = new TileCoordinate
                {
                    Zoom = int.Parse(parts[1], CultureInfo.InvariantCulture),
                    X = long.Parse(parts[2], CultureInfo.InvariantCulture),
                    Y = long.Parse(parts[3], CultureInfo.InvariantCulture)
                }
            };
        }
    }
}
