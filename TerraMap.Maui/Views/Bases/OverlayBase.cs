// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Maui.Controls;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Views;
using TerraMap.Views.Models.Components;

namespace TerraMap.Maui.Views.Bases
{
    /// <summary>
    /// Keeps its content at a place on the map, or at a feature that moves. The middle of the
    /// content's bottom edge is at the place. Put it inside a <c>MapComponent</c>.
    /// </summary>
    public class OverlayBase : ContentView
    {
        /// <summary>
        /// Defines the <see cref="Renderer"/> property.
        /// </summary>
        public static readonly BindableProperty RendererProperty = BindableProperty.Create(
            nameof(Renderer),
            typeof(IOverlayMapRenderer),
            typeof(OverlayBase),
            propertyChanged: (bindable, oldValue, newValue) => ((OverlayBase)bindable).OnRendererChanged(
                oldValue as IOverlayMapRenderer,
                newValue as IOverlayMapRenderer));

        /// <summary>
        /// Defines the <see cref="Anchor"/> property.
        /// </summary>
        public static readonly BindableProperty AnchorProperty =
            BindableProperty.Create(nameof(Anchor), typeof(MapAnchor), typeof(OverlayBase),
                propertyChanged: (bindable, _, newValue) =>
                    ((OverlayBase)bindable).overlayTracker.UseAnchor((MapAnchor)newValue));

        /// <summary>
        /// Defines the <see cref="Distance"/> property.
        /// </summary>
        public static readonly BindableProperty DistanceProperty =
            BindableProperty.Create(nameof(Distance), typeof(double), typeof(OverlayBase), defaultValue: 0d,
                propertyChanged: (bindable, _, _) => ((OverlayBase)bindable).ShowPlace());

        private readonly OverlayTracker overlayTracker;

        public OverlayBase()
        {
            HorizontalOptions = LayoutOptions.Start;
            VerticalOptions = LayoutOptions.Start;
            this.overlayTracker = new OverlayTracker(action => Dispatcher.Dispatch(action));
            this.overlayTracker.PointChanged += (_, _) => ShowPlace();
            this.overlayTracker.Moved += (_, eventArgs) => OnMoved(eventArgs);
            SizeChanged += (_, _) => ShowPlace();
            ShowPlace();
        }

        /// <summary>
        /// Occurs while the user moves the content, and when the movement has ended.
        /// </summary>
        public event EventHandler<OverlayMovedEventArgs> Moved;

        /// <summary>
        /// Gets or sets the renderer of the map. A <c>MapComponent</c> sets it for the controls inside
        /// it once the map is there.
        /// </summary>
        public IOverlayMapRenderer Renderer
        {
            get => (IOverlayMapRenderer)GetValue(RendererProperty);
            set => SetValue(RendererProperty, value);
        }

        /// <summary>
        /// Gets or sets the place or the feature to stay at, or null to show nothing.
        /// </summary>
        public MapAnchor Anchor
        {
            get => (MapAnchor)GetValue(AnchorProperty);
            set => SetValue(AnchorProperty, value);
        }

        /// <summary>
        /// Gets or sets how many device-independent units the content is above its place.
        /// </summary>
        public double Distance
        {
            get => (double)GetValue(DistanceProperty);
            set => SetValue(DistanceProperty, value);
        }

        /// <summary>
        /// Lets the user drag the content by a layer that covers it.
        /// </summary>
        protected void UseDragLayer(DragLayerBase dragLayerBase)
        {
            dragLayerBase.Pressed += (_, position) => this.overlayTracker.Press(GetMapPoint(position));
            dragLayerBase.Dragged += async (_, position) => await this.overlayTracker.MoveAsync(GetMapPoint(position));
            dragLayerBase.Released += async (_, _) => await this.overlayTracker.ReleaseAsync();
            dragLayerBase.Cancelled += (_, _) => this.overlayTracker.Cancel();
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

        // MAUI measures only what is visible, so the content is transparent until its size is known.
        private void ShowPlace()
        {
            ScreenPoint? place = this.overlayTracker.Point;
            IsVisible = place is not null;
            Opacity = Width > 0 ? 1 : 0;

            if (place is ScreenPoint placePoint && Width > 0)
            {
                TranslationX = placePoint.X - Width / 2;
                TranslationY = placePoint.Y - Height - Distance;
            }
        }

        private ScreenPoint GetMapPoint(ScreenPoint position) =>
            new ScreenPoint(TranslationX + position.X, TranslationY + position.Y);
    }
}
