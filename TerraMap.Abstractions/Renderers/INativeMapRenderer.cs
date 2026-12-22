// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Renderers
{
    /// <summary>
    /// Defines a renderer that draws in a view of the operating system. The UI control that shows
    /// the map puts that view on the screen.
    /// </summary>
    public interface INativeMapRenderer : IMapRenderer
    {
        /// <summary>
        /// Gets the view that shows the map, such as an <c>Android.Views.View</c> or a <c>UIView</c>.
        /// </summary>
        object NativeView { get; }
    }
}
