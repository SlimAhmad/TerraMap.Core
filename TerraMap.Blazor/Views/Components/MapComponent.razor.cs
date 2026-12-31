// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using TerraMap.Abstractions.Maps;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Views.Models.Components;
using TerraMap.Views.Services.Views.MapViews;

namespace TerraMap.Blazor.Views.Components
{
    /// <summary>
    /// Shows a map with its tiles and credits. It also shows when the map is loading, and when it
    /// can't be shown. The component fills its parent element, so give the parent a height.
    /// </summary>
    public partial class MapComponent : ComponentBase, IAsyncDisposable
    {
        /// <summary>
        /// Gets or sets the client whose tiles the map shows. It's all that a simple map needs: the
        /// component then creates the renderer itself, and also disposes it. So
        /// leave <see cref="Renderer"/>, <see cref="MapViewService"/> and <see cref="MapSourceId"/>
        /// alone. The app owns the client.
        /// </summary>
        [Parameter]
        public ITerraMapClient TerraMapClient { get; set; }

        /// <summary>
        /// Gets or sets the renderer that draws the map. Use one renderer for each component. The
        /// app owns the renderer and disposes it.
        /// </summary>
        [Parameter]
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
        /// Gets or sets the service that finds the tiles of <see cref="MapSourceId"/>.
        /// </summary>
        [Parameter]
        public IMapViewService MapViewService { get; set; }

        /// <summary>
        /// Gets or sets the id under which the renderer knows the tile client to show, or null for
        /// no tiles.
        /// </summary>
        [Parameter]
        public string MapSourceId { get; set; }

        /// <summary>
        /// Gets or sets the text that users see when the map can't be shown.
        /// </summary>
        [Parameter]
        public string ErrorText { get; set; } = "The map can't be shown right now. Try again later.";

        /// <summary>
        /// Gets or sets the text that screen readers read while the map is loading.
        /// </summary>
        [Parameter]
        public string LoadingText { get; set; } = "Loading the map";

        /// <summary>
        /// Gets or sets what appears over the map, such as a legend, popups and pins.
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>
        /// Occurs when the map and its tiles are there, and the app can add its own layers.
        /// </summary>
        [Parameter]
        public EventCallback Ready { get; set; }

        /// <summary>
        /// Occurs when the map can't start, or when its tiles can't be found.
        /// </summary>
        [Parameter]
        public EventCallback<Exception> Failed { get; set; }

        /// <summary>
        /// Gets or sets the other attributes of the element that shows the map, such as
        /// <c>aria-label</c>.
        /// </summary>
        [Parameter(CaptureUnmatchedValues = true)]
        public IReadOnlyDictionary<string, object> AdditionalAttributes { get; set; }

        /// <summary>
        /// Gets whether the component is loading, shows the map, or shows an error.
        /// </summary>
        public ComponentState State { get; private set; }

        /// <inheritdoc />
        protected override async Task OnParametersSetAsync()
        {
            await ShowClientAsync();

            if (Renderer != this.shownRenderer)
            {
                this.shownRenderer = Renderer;
                this.startedRenderer = null;
                this.shownMapView = null;
                State = ComponentState.Loading;
            }
            else if (MapViewService != this.shownMapViewService || MapSourceId != this.shownMapSourceId)
            {
                await ShowTilesAsync();
            }
        }

        private async Task StartAsync()
        {
            this.startedRenderer = Renderer;
            await ShowTilesAsync();
        }

        private async Task ReportFailureAsync(Exception exception)
        {
            if (State is ComponentState.Loading)
            {
                State = ComponentState.Error;
            }

            await Failed.InvokeAsync(exception);
        }
    }
}
