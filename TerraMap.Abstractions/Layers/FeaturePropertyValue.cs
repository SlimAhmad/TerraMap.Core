// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Layers
{
    /// <summary>
    /// Represents a style value that each feature sets for itself. Use it as a value in
    /// <see cref="MapLayer.StyleProperties"/> to give, for example, every vehicle of one layer its
    /// own rotation.
    /// </summary>
    public class FeaturePropertyValue
    {
        /// <summary>
        /// Gets or sets the name in <see cref="MapFeature.Properties"/> that holds the value.
        /// </summary>
        public string PropertyName { get; set; }
    }
}
