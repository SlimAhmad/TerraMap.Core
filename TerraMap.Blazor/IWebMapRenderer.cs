// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using TerraMap.Abstractions.Renderers;
using TerraMap.Blazor.Models.Renderers;

namespace TerraMap.Blazor
{
    /// <summary>
    /// Defines a map renderer that draws in an element of a web page. The base component that owns
    /// the element calls the members that <see cref="IMapRenderer"/> doesn't have.
    /// </summary>
    public interface IWebMapRenderer : IAnimatedMapRenderer
    {
        /// <summary>
        /// Occurs while the user moves an overlay, and once more when the user lets go of it.
        /// </summary>
        event EventHandler<WebMapOverlayMovedEventArgs> OverlayMoved;

        /// <summary>
        /// Sets the element that shows the map. Call it before
        /// <see cref="IMapRenderer.InitializeAsync"/>.
        /// </summary>
        ValueTask AttachAsync(ElementReference mapElement, CancellationToken cancellationToken = default);

        /// <summary>
        /// Keeps an element of the page at its place on the map while the map or the feature that
        /// it follows moves. An overlay with a known id is replaced.
        /// </summary>
        ValueTask AddOrUpdateOverlayAsync(
            WebMapOverlay webMapOverlay,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Stops placing the element of an overlay. The element itself stays on the page.
        /// </summary>
        ValueTask RemoveOverlayByIdAsync(string webMapOverlayId, CancellationToken cancellationToken = default);
    }
}
