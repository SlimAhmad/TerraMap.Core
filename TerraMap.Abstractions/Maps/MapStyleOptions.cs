// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Maps
{
    /// <summary>
    /// Represents how a style that can be adjusted looks. A style ignores the options that it
    /// doesn't have.
    /// </summary>
    public class MapStyleOptions
    {
        /// <summary>
        /// Gets or sets the light on the map.
        /// </summary>
        public MapLightType Light { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether buildings, trees and landmarks stand on the map.
        /// They're seen best with a tilted camera that is close to the ground.
        /// </summary>
        public bool AreObjectsShown { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether buildings have detailed walls with windows.
        /// </summary>
        public bool AreFacadesShown { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether roads show their lanes and markings, in the
        /// places where the provider knows them.
        /// </summary>
        public bool AreLanesShown { get; set; }
    }
}
