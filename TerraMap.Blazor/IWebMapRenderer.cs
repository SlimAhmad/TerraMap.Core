// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using TerraMap.Abstractions.Renderers;

namespace TerraMap.Blazor
{
    /// <summary>
    /// Defines a map renderer that draws in an element of a web page. The base component that owns
    /// the element calls the member that <see cref="IMapRenderer"/> doesn't have.
    /// </summary>
    public interface IWebMapRenderer : IAnimatedMapRenderer
    {
        /// <summary>
        /// Sets the element that shows the map. Call it before
        /// <see cref="IMapRenderer.InitializeAsync"/>.
        /// </summary>
        ValueTask AttachAsync(ElementReference mapElement, CancellationToken cancellationToken = default);
    }
}
