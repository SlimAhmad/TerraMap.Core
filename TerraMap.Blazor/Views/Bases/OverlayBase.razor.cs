// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using TerraMap.Abstractions.Maps;
using TerraMap.Blazor.Models.Renderers;

namespace TerraMap.Blazor.Views.Bases
{
    /// <summary>
    /// Keeps its content at a place on the map while the map or the place moves. The top left corner
    /// of the content is at that place, so shift the content with CSS if another point should be
    /// there. Put this element inside <c>MapComponent</c>.
    /// </summary>
    public partial class OverlayBase : ComponentBase, IAsyncDisposable
    {
        private readonly string id = Guid.NewGuid().ToString();
        private ElementReference overlayElement;
        private IWebMapRenderer usedRenderer;
        private MapAnchor shownAnchor;
        private bool isShownDraggable;
        private bool isMoving;
        private bool isDisposed;

        /// <summary>
        /// Gets or sets the renderer of the map. <c>MapComponent</c> sets it once the map is there.
        /// </summary>
        [CascadingParameter]
        public IWebMapRenderer Renderer { get; set; }

        /// <summary>
        /// Gets or sets the place on the map. Without a place, the content isn't there.
        /// </summary>
        [Parameter]
        public MapAnchor Anchor { get; set; }

        /// <summary>
        /// Gets or sets whether the user can drag the content, or move it with the arrow keys.
        /// </summary>
        [Parameter]
        public bool IsDraggable { get; set; }

        /// <summary>
        /// Occurs while the user moves the content, and when the user lets go of it. Set
        /// <see cref="Anchor"/> to the new position to keep it there. Otherwise the content goes back.
        /// </summary>
        [Parameter]
        public EventCallback<WebMapOverlayMovedEventArgs> Moved { get; set; }

        /// <summary>
        /// Gets or sets extra CSS classes for the element.
        /// </summary>
        [Parameter]
        public string CssClass { get; set; }

        /// <summary>
        /// Gets or sets what appears on the map.
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>
        /// Gets or sets the other attributes of the element, such as <c>aria-label</c>.
        /// </summary>
        [Parameter(CaptureUnmatchedValues = true)]
        public IReadOnlyDictionary<string, object> AdditionalAttributes { get; set; }

        /// <summary>
        /// Takes the content off the map.
        /// </summary>
        public async ValueTask DisposeAsync()
        {
            this.isDisposed = true;
            await LeaveRendererAsync();
            GC.SuppressFinalize(this);
        }

        /// <inheritdoc />
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (Renderer != this.usedRenderer)
            {
                await LeaveRendererAsync();
                UseRenderer();
            }

            if (HasPlace() is false)
            {
                await HideAsync(this.usedRenderer);
            }
            else if (this.usedRenderer is not null && this.isMoving is false && IsShown() is false)
            {
                await ShowAsync(this.usedRenderer);
            }
        }

        private void UseRenderer()
        {
            if (Renderer is not null && this.isDisposed is false)
            {
                this.usedRenderer = Renderer;
                this.usedRenderer.OverlayMoved += ReportMove;
            }
        }

        private async ValueTask LeaveRendererAsync()
        {
            IWebMapRenderer previousRenderer = this.usedRenderer;
            this.usedRenderer = null;

            if (previousRenderer is not null)
            {
                previousRenderer.OverlayMoved -= ReportMove;
            }

            await HideAsync(previousRenderer);
        }

        private async ValueTask HideAsync(IWebMapRenderer webMapRenderer)
        {
            bool wasShown = this.shownAnchor is not null;
            this.shownAnchor = null;
            this.isMoving = false;

            if (wasShown)
            {
                await webMapRenderer.RemoveOverlayByIdAsync(this.id);
            }
        }

        private async ValueTask ShowAsync(IWebMapRenderer webMapRenderer)
        {
            this.shownAnchor = Copy(Anchor);
            this.isShownDraggable = IsDraggable;

            var webMapOverlay = new WebMapOverlay
            {
                Id = this.id,
                Element = this.overlayElement,
                Anchor = this.shownAnchor,
                IsDraggable = IsDraggable
            };

            await webMapRenderer.AddOrUpdateOverlayAsync(webMapOverlay);
        }

        private void ReportMove(object sender, WebMapOverlayMovedEventArgs arguments)
        {
            if (arguments.OverlayId == this.id)
            {
                _ = InvokeAsync(() => ReportMoveAsync(arguments));
            }
        }

        private async Task ReportMoveAsync(WebMapOverlayMovedEventArgs arguments)
        {
            // The page already shows the content where the user holds it.
            this.isMoving = arguments.IsFinished is false;

            try
            {
                await Moved.InvokeAsync(arguments);
            }
            catch (Exception exception)
            {
                await DispatchExceptionAsync(exception);
            }

            if (arguments.IsFinished && this.isDisposed is false)
            {
                this.shownAnchor = new MapAnchor();
                StateHasChanged();
            }
        }
    }
}
