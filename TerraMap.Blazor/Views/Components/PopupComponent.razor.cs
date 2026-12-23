// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Blazor.Views.Components
{
    /// <summary>
    /// Shows a popup above a place on the map, or above a marker that it follows. Set
    /// <see cref="Title"/> and <see cref="Text"/> for a simple popup, or put your own content in it.
    /// Use it inside <see cref="MapComponent"/>.
    /// </summary>
    public partial class PopupComponent : ComponentBase
    {
        /// <summary>
        /// Gets or sets the place of the popup, or null to follow <see cref="MarkerId"/>.
        /// </summary>
        [Parameter]
        public Coordinate Coordinate { get; set; }

        /// <summary>
        /// Gets or sets the id of the marker that the popup follows, such as a vehicle that moves.
        /// </summary>
        [Parameter]
        public string MarkerId { get; set; }

        /// <summary>
        /// Gets or sets the id of the source that has the marker. The client of TerraMap.Markers
        /// uses "markers", unless its configuration has another layer id.
        /// </summary>
        [Parameter]
        public string MarkerSourceId { get; set; } = "markers";

        /// <summary>
        /// Gets or sets the title. Screen readers also read it as the name of the popup, so set it
        /// for your own content too.
        /// </summary>
        [Parameter]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the text below the title.
        /// </summary>
        [Parameter]
        public string Text { get; set; }

        /// <summary>
        /// Gets or sets your own content, which replaces the title and the text.
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>
        /// Gets or sets whether the popup is there.
        /// </summary>
        [Parameter]
        public bool IsOpen { get; set; } = true;

        /// <summary>
        /// Occurs when the user closes the popup.
        /// </summary>
        [Parameter]
        public EventCallback<bool> IsOpenChanged { get; set; }

        /// <summary>
        /// Gets or sets whether the popup has a button that closes it.
        /// </summary>
        [Parameter]
        public bool HasCloseButton { get; set; } = true;

        /// <summary>
        /// Gets or sets the text that screen readers read for the button that closes the popup.
        /// </summary>
        [Parameter]
        public string CloseText { get; set; } = "Close";

        /// <summary>
        /// Gets or sets whether the popup has a box with an arrow around the content. Without it, the
        /// content has no style of its own.
        /// </summary>
        [Parameter]
        public bool HasFrame { get; set; } = true;

        /// <summary>
        /// Gets or sets how many pixels the popup is above its place, so that it doesn't cover the
        /// marker.
        /// </summary>
        [Parameter]
        public double Distance { get; set; } = 16;

        /// <summary>
        /// Gets or sets extra CSS classes for the popup. The classes can set the variables
        /// <c>--terramap-popup-background</c>, <c>--terramap-popup-color</c> and
        /// <c>--terramap-popup-max-width</c>.
        /// </summary>
        [Parameter]
        public string CssClass { get; set; }

        /// <summary>
        /// Gets or sets the other attributes of the popup.
        /// </summary>
        [Parameter(CaptureUnmatchedValues = true)]
        public IReadOnlyDictionary<string, object> AdditionalAttributes { get; set; }

        private MapAnchor GetAnchor()
        {
            return Coordinate is null && MarkerId is null
                ? null
                : new MapAnchor
                {
                    Coordinate = Coordinate,
                    SourceId = MarkerSourceId,
                    FeatureId = MarkerId
                };
        }

        private string GetDistanceStyle() =>
            string.Create(CultureInfo.InvariantCulture, $"--terramap-popup-distance: {Distance}px");

        private async Task CloseAsync()
        {
            IsOpen = false;
            await IsOpenChanged.InvokeAsync(false);
        }
    }
}
