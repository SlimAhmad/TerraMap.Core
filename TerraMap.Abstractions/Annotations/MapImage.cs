// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Annotations
{
    /// <summary>
    /// Represents an image that markers can use.
    /// </summary>
    public class MapImage
    {
        /// <summary>
        /// Gets or sets the id that markers refer to.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the encoded image.
        /// </summary>
        public byte[] Content { get; set; }

        /// <summary>
        /// Gets or sets the number of image pixels per device-independent pixel.
        /// </summary>
        public double PixelRatio { get; set; }
    }
}
