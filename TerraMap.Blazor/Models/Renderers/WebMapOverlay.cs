// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Components;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Blazor.Models.Renderers
{
    /// <summary>
    /// Describes an element of the page that stays at a place on the map, such as a popup or a pin.
    /// </summary>
    public class WebMapOverlay
    {
        /// <summary>
        /// Gets or sets the unique id of the overlay.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the element to place. It needs an absolute position at the top left of an
        /// element that covers the same area as the map.
        /// </summary>
        public ElementReference Element { get; set; }

        /// <summary>
        /// Gets or sets the place on the map. The element is hidden while the feature that it
        /// follows isn't there.
        /// </summary>
        public MapAnchor Anchor { get; set; }

        /// <summary>
        /// Gets or sets whether the user can drag the element, or move it with the arrow keys.
        /// </summary>
        public bool IsDraggable { get; set; }
    }
}
