// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Blazor.Views.Bases
{
    /// <summary>
    /// Shows the map of a web renderer. The user can drag, zoom, turn and tilt the map, and tap
    /// features. The map fills its parent element, so give the parent a height. The app owns the
    /// renderer and disposes it.
    /// </summary>
    public partial class MapBase : ComponentBase
    {
        private ElementReference mapElement;
        private IWebMapRenderer initializedRenderer;

        /// <summary>
        /// Gets or sets the renderer that draws the map. Use one renderer for each component.
        /// </summary>
        [Parameter, EditorRequired]
        public IWebMapRenderer Renderer { get; set; }

        /// <summary>
        /// Gets or sets where the map starts, or null for the whole world. Call the renderer to move the
        /// camera later.
        /// </summary>
        [Parameter]
        public MapCamera InitialCamera { get; set; }

        /// <summary>
        /// Gets or sets the limits of the camera, or null for the limits of the renderer.
        /// They apply when the map starts.
        /// </summary>
        [Parameter]
        public CameraConstraints Constraints { get; set; }

        /// <summary>
        /// Gets or sets extra CSS classes for the element that shows the map.
        /// </summary>
        [Parameter]
        public string CssClass { get; set; }

        /// <summary>
        /// Occurs when the map is on the page and can take sources and layers.
        /// </summary>
        [Parameter]
        public EventCallback Ready { get; set; }

        /// <summary>
        /// Occurs when the renderer can't start the map. Without a handler, the exception goes to
        /// Blazor.
        /// </summary>
        [Parameter]
        public EventCallback<Exception> Failed { get; set; }

        /// <summary>
        /// Gets or sets the other attributes of the element, such as <c>aria-label</c>.
        /// </summary>
        [Parameter(CaptureUnmatchedValues = true)]
        public IReadOnlyDictionary<string, object> AdditionalAttributes { get; set; }

        /// <inheritdoc />
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (Renderer is null || Renderer == this.initializedRenderer)
            {
                return;
            }

            this.initializedRenderer = Renderer;

            try
            {
                await InitializeRendererAsync(Renderer);
            }
            catch (Exception exception) when (Failed.HasDelegate)
            {
                await Failed.InvokeAsync(exception);

                return;
            }

            await Ready.InvokeAsync();
        }

        private async ValueTask InitializeRendererAsync(IWebMapRenderer webMapRenderer)
        {
            var mapState = new MapState
            {
                Camera = InitialCamera ?? new MapCamera { Center = new Coordinate() },
                Constraints = Constraints
            };

            await webMapRenderer.AttachAsync(this.mapElement);
            await webMapRenderer.InitializeAsync(mapState);
        }
    }
}
