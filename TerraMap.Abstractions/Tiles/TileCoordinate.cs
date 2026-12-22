// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Tiles
{
    /// <summary>
    /// Represents the address of one map tile in the XYZ scheme, where row 0 is in the north.
    /// </summary>
    public class TileCoordinate
    {
        /// <summary>
        /// Gets or sets the zoom level, from 0 to 30.
        /// </summary>
        public int Zoom { get; set; }

        /// <summary>
        /// Gets or sets the column, counted from the 180th meridian to the east.
        /// </summary>
        public long X { get; set; }

        /// <summary>
        /// Gets or sets the row, counted from the north to the south.
        /// </summary>
        public long Y { get; set; }
    }
}
