// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;

namespace TerraMap.Abstractions.RouteMatrices
{
    /// <summary>
    /// Represents how long it takes to go from each origin to each destination.
    /// </summary>
    public class RouteMatrix
    {
        /// <summary>
        /// Gets or sets a cell for each pair, by origin first and then by destination.
        /// </summary>
        public List<RouteMatrixCell> Cells { get; set; }
    }
}
