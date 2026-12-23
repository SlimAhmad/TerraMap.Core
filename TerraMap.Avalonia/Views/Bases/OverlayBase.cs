// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Views;
using TerraMap.Views.Models.Components;

namespace TerraMap.Avalonia.Views.Bases
{
    /// <summary>
    /// Keeps its child at a place on the map, or at a feature that moves. The middle of the child's
    /// bottom edge is at the place. Put it inside a <c>MapComponent</c>, where it covers the map and
    /// lets the user reach everything beside the child.
    /// </summary>
    public class OverlayBase : Decorator
    {
        /// <summary>
        /// Defines the <see cref="Renderer"/> property.
        /// </summary>
        public static readonly StyledProperty<IOverlayMapRenderer> RendererProperty =
            AvaloniaProperty.Register<OverlayBase, IOverlayMapRenderer>(nameof(Renderer), inherits: true);

        /// <summary>
        /// Defines the <see cref="Anchor"/> property.
        /// </summary>
        public static readonly StyledProperty<MapAnchor> AnchorProperty =
            AvaloniaProperty.Register<OverlayBase, MapAnchor>(nameof(Anchor));

        /// <summary>
        /// Defines the <see cref="Distance"/> property.
        /// </summary>
        public static readonly StyledProperty<double> DistanceProperty =
            AvaloniaProperty.Register<OverlayBase, double>(nameof(Distance));

        /// <summary>
        /// Defines the <see cref="IsDraggable"/> property.
        /// </summary>
        public static readonly StyledProperty<bool> IsDraggableProperty =
            AvaloniaProperty.Register<OverlayBase, bool>(nameof(IsDraggable));

        private const double KeyMoveDistance = 10;
        private readonly OverlayTracker overlayTracker;

        static OverlayBase() =>
            AffectsArrange<OverlayBase>(DistanceProperty);

        public OverlayBase()
        {
            ClipToBounds = true;

            this.overlayTracker = new OverlayTracker(action =>
                Dispatcher.UIThread.Post(action, DispatcherPriority.Render));

            this.overlayTracker.Moved += (_, eventArgs) => OnMoved(eventArgs);
        }

        /// <summary>
        /// Occurs while the user moves the child, and when the movement has ended.
        /// </summary>
        public event EventHandler<OverlayMovedEventArgs> Moved;

        /// <summary>
        /// Gets or sets the renderer of the map. A <c>MapComponent</c> sets it for the controls inside
        /// it once the map is there.
        /// </summary>
        public IOverlayMapRenderer Renderer
        {
            get => GetValue(RendererProperty);
            set => SetValue(RendererProperty, value);
        }

        /// <summary>
        /// Gets or sets the place or the feature to stay at, or null to show nothing.
        /// </summary>
        public MapAnchor Anchor
        {
            get => GetValue(AnchorProperty);
            set => SetValue(AnchorProperty, value);
        }

        /// <summary>
        /// Gets or sets how many pixels the child is above its place.
        /// </summary>
        public double Distance
        {
            get => GetValue(DistanceProperty);
            set => SetValue(DistanceProperty, value);
        }

        /// <summary>
        /// Gets or sets whether the user can drag the child, or move it with the arrow keys.
        /// </summary>
        public bool IsDraggable
        {
            get => GetValue(IsDraggableProperty);
            set => SetValue(IsDraggableProperty, value);
        }

        /// <summary>
        /// Raises <see cref="Moved"/>.
        /// </summary>
        protected virtual void OnMoved(OverlayMovedEventArgs eventArgs) =>
            Moved?.Invoke(this, eventArgs);

        /// <summary>
        /// Starts to use another renderer. One of them is null when the control enters or leaves a map.
        /// </summary>
        protected virtual void OnRendererChanged(IOverlayMapRenderer oldRenderer, IOverlayMapRenderer newRenderer) =>
            this.overlayTracker.UseRenderer(newRenderer);
    }
}
