// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Layers
{
    /// <summary>
    /// Defines the names to use in <see cref="MapLayer.StyleProperties"/>. They match the MapLibre
    /// style specification. Colors are written as #RRGGBB or #RRGGBBAA, sizes are in
    /// device-independent pixels, and opacities go from 0 to 1. A <see cref="FeaturePropertyValue"/>
    /// takes the value from each feature.
    /// </summary>
    public static class MapStyleProperties
    {
        /// <summary>The opacity of a raster layer.</summary>
        public const string RasterOpacity = "raster-opacity";

        /// <summary>The color of a filled area.</summary>
        public const string FillColor = "fill-color";

        /// <summary>The opacity of a filled area.</summary>
        public const string FillOpacity = "fill-opacity";

        /// <summary>The color of the edge of a filled area.</summary>
        public const string FillOutlineColor = "fill-outline-color";

        /// <summary>The color of a line.</summary>
        public const string LineColor = "line-color";

        /// <summary>The opacity of a line.</summary>
        public const string LineOpacity = "line-opacity";

        /// <summary>The width of a line.</summary>
        public const string LineWidth = "line-width";

        /// <summary>The color of a circle.</summary>
        public const string CircleColor = "circle-color";

        /// <summary>The opacity of a circle.</summary>
        public const string CircleOpacity = "circle-opacity";

        /// <summary>The radius of a circle.</summary>
        public const string CircleRadius = "circle-radius";

        /// <summary>The color of the edge of a circle.</summary>
        public const string CircleStrokeColor = "circle-stroke-color";

        /// <summary>The width of the edge of a circle.</summary>
        public const string CircleStrokeWidth = "circle-stroke-width";

        /// <summary>The part of an icon that sits on the position, either "center" or "bottom".</summary>
        public const string IconAnchor = "icon-anchor";

        /// <summary>The id of the image that an icon shows.</summary>
        public const string IconImage = "icon-image";

        /// <summary>The opacity of an icon.</summary>
        public const string IconOpacity = "icon-opacity";

        /// <summary>The rotation of an icon in degrees clockwise.</summary>
        public const string IconRotation = "icon-rotate";

        /// <summary>
        /// What an icon keeps its rotation to when the map turns: "map" or "viewport".
        /// </summary>
        public const string IconRotationAlignment = "icon-rotation-alignment";

        /// <summary>The scale of an icon, where 1 is the size of the image.</summary>
        public const string IconSize = "icon-size";
    }
}
