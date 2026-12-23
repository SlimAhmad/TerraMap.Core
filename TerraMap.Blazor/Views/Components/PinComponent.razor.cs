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
using TerraMap.Abstractions.Renderers;
using TerraMap.Blazor.Models.Renderers;

namespace TerraMap.Blazor.Views.Components
{
    /// <summary>
    /// Shows a pin that the user can move to choose a place, such as a pickup point. The user drags
    /// it, moves it with the arrow keys, or taps the map. Use it inside <see cref="MapComponent"/>.
    /// </summary>
    public partial class PinComponent : ComponentBase, IDisposable
    {
        private IWebMapRenderer usedRenderer;

        /// <summary>
        /// Gets or sets the renderer of the map. <see cref="MapComponent"/> sets it once the map is
        /// there.
        /// </summary>
        [CascadingParameter]
        public IWebMapRenderer Renderer { get; set; }

        /// <summary>
        /// Gets or sets where the pin is. Without a coordinate, the pin appears when the user taps
        /// the map, if <see cref="IsMovedByTap"/> is set.
        /// </summary>
        [Parameter]
        public Coordinate Coordinate { get; set; }

        /// <summary>
        /// Occurs while the pin moves, and when the user has chosen a place.
        /// </summary>
        [Parameter]
        public EventCallback<Coordinate> CoordinateChanged { get; set; }

        /// <summary>
        /// Occurs only when the user has chosen a place, so it's the time to look up its address.
        /// </summary>
        [Parameter]
        public EventCallback<Coordinate> Chosen { get; set; }

        /// <summary>
        /// Gets or sets whether the user can drag the pin, or move it with the arrow keys.
        /// </summary>
        [Parameter]
        public bool IsDraggable { get; set; } = true;

        /// <summary>
        /// Gets or sets whether a tap on the map moves the pin there.
        /// </summary>
        [Parameter]
        public bool IsMovedByTap { get; set; }

        /// <summary>
        /// Gets or sets the name that screen readers read for the pin.
        /// </summary>
        [Parameter]
        public string Label { get; set; } = "Pin";

        /// <summary>
        /// Gets or sets what screen readers call a pin that the user can move.
        /// </summary>
        [Parameter]
        public string MovableText { get; set; } = "pin that the arrow keys move";

        /// <summary>
        /// Gets or sets your own pin, or null for the default one. The middle of its bottom edge is
        /// at the coordinate.
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>
        /// Gets or sets extra CSS classes for the pin. The classes can set the variable
        /// <c>--terramap-pin-color</c>.
        /// </summary>
        [Parameter]
        public string CssClass { get; set; }

        /// <summary>
        /// Gets or sets the other attributes of the pin.
        /// </summary>
        [Parameter(CaptureUnmatchedValues = true)]
        public IReadOnlyDictionary<string, object> AdditionalAttributes { get; set; }

        /// <summary>
        /// Stops listening to taps on the map.
        /// </summary>
        public void Dispose()
        {
            UseRenderer(webMapRenderer: null);
            GC.SuppressFinalize(this);
        }

        /// <inheritdoc />
        protected override void OnParametersSet()
        {
            if (Renderer != this.usedRenderer)
            {
                UseRenderer(Renderer);
            }
        }

        private void UseRenderer(IWebMapRenderer webMapRenderer)
        {
            if (this.usedRenderer is not null)
            {
                this.usedRenderer.MapTapped -= MoveToTap;
            }

            this.usedRenderer = webMapRenderer;

            if (this.usedRenderer is not null)
            {
                this.usedRenderer.MapTapped += MoveToTap;
            }
        }

        private MapAnchor GetAnchor()
        {
            var mapAnchor = new MapAnchor();
            mapAnchor.Coordinate = Coordinate;

            return mapAnchor;
        }

        private void MoveToTap(object sender, MapTappedEventArgs arguments)
        {
            if (IsMovedByTap)
            {
                _ = InvokeAsync(() => MoveToTapAsync(arguments.Coordinate));
            }
        }

        private async Task MoveToTapAsync(Coordinate coordinate)
        {
            try
            {
                await MoveToAsync(coordinate, isChosen: true);
                StateHasChanged();
            }
            catch (Exception exception)
            {
                await DispatchExceptionAsync(exception);
            }
        }

        private Task MoveAsync(WebMapOverlayMovedEventArgs arguments) =>
            MoveToAsync(arguments.Coordinate, arguments.IsFinished);

        private async Task MoveToAsync(Coordinate coordinate, bool isChosen)
        {
            Coordinate = coordinate;
            await CoordinateChanged.InvokeAsync(coordinate);

            if (isChosen)
            {
                await Chosen.InvokeAsync(coordinate);
            }
        }
    }
}
