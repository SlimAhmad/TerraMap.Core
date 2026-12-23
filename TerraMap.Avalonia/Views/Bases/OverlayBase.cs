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
        private IOverlayMapRenderer usedRenderer;
        private bool isAttached;

        static OverlayBase() =>
            AffectsArrange<OverlayBase>(DistanceProperty);

        public OverlayBase()
        {
            ClipToBounds = true;

            this.overlayTracker = new OverlayTracker(action =>
                Dispatcher.UIThread.Post(action, DispatcherPriority.Render));

            this.overlayTracker.PointChanged += OnPointChanged;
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

        /// <inheritdoc />
        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs eventArgs)
        {
            base.OnAttachedToVisualTree(eventArgs);
            this.isAttached = true;
            UseRenderer(Renderer);
        }

        /// <inheritdoc />
        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs eventArgs)
        {
            this.isAttached = false;
            UseRenderer(newRenderer: null);
            base.OnDetachedFromVisualTree(eventArgs);
        }

        /// <inheritdoc />
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);

            if (change.Property == RendererProperty && this.isAttached)
            {
                UseRenderer(Renderer);
            }
            else if (change.Property == AnchorProperty)
            {
                this.overlayTracker.UseAnchor(Anchor);
            }
            else if (change.Property == ChildProperty || change.Property == IsDraggableProperty)
            {
                ShowChild();
            }
        }

        /// <inheritdoc />
        protected override Size MeasureOverride(Size availableSize)
        {
            Child?.Measure(availableSize);

            return new Size();
        }

        /// <inheritdoc />
        protected override Size ArrangeOverride(Size finalSize)
        {
            if (Child is not null && this.overlayTracker.Point is ScreenPoint place)
            {
                Size childSize = Child.DesiredSize;

                var position = new Point(
                    x: place.X - childSize.Width / 2,
                    y: place.Y - childSize.Height - Distance);

                Child.Arrange(new Rect(position, childSize));
            }

            return finalSize;
        }

        /// <inheritdoc />
        protected override void OnPointerPressed(PointerPressedEventArgs eventArgs)
        {
            base.OnPointerPressed(eventArgs);

            if (IsDraggable
                && eventArgs.Handled is false
                && eventArgs.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            {
                Child.Focus(NavigationMethod.Pointer);
                this.overlayTracker.Press(GetScreenPoint(eventArgs));
                eventArgs.Pointer.Capture(this);
                eventArgs.Handled = true;
            }
        }

        /// <inheritdoc />
        protected override async void OnPointerMoved(PointerEventArgs eventArgs)
        {
            base.OnPointerMoved(eventArgs);

            if (eventArgs.Pointer.Captured == this)
            {
                eventArgs.Handled = true;
                await this.overlayTracker.MoveAsync(GetScreenPoint(eventArgs));
            }
        }

        /// <inheritdoc />
        protected override async void OnPointerReleased(PointerReleasedEventArgs eventArgs)
        {
            base.OnPointerReleased(eventArgs);

            if (eventArgs.Pointer.Captured == this)
            {
                eventArgs.Handled = true;
                await this.overlayTracker.ReleaseAsync();
            }
        }

        /// <inheritdoc />
        protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs eventArgs)
        {
            base.OnPointerCaptureLost(eventArgs);
            this.overlayTracker.Cancel();
        }

        /// <inheritdoc />
        protected override async void OnKeyDown(KeyEventArgs eventArgs)
        {
            base.OnKeyDown(eventArgs);

            Vector? direction = eventArgs.Key switch
            {
                Key.Left => new Vector(x: -1, y: 0),
                Key.Right => new Vector(x: 1, y: 0),
                Key.Up => new Vector(x: 0, y: -1),
                Key.Down => new Vector(x: 0, y: 1),
                _ => null
            };

            if (IsDraggable && eventArgs.Handled is false && direction is Vector keyDirection)
            {
                eventArgs.Handled = true;

                await this.overlayTracker.MoveByAsync(
                    deltaX: keyDirection.X * KeyMoveDistance,
                    deltaY: keyDirection.Y * KeyMoveDistance);
            }
        }

        private void UseRenderer(IOverlayMapRenderer newRenderer)
        {
            IOverlayMapRenderer oldRenderer = this.usedRenderer;

            if (oldRenderer != newRenderer)
            {
                this.usedRenderer = newRenderer;
                OnRendererChanged(oldRenderer, newRenderer);
            }
        }

        private void OnPointChanged(object sender, EventArgs eventArgs)
        {
            ShowChild();
            InvalidateArrange();
        }

        private void ShowChild()
        {
            if (Child is not null)
            {
                Child.IsVisible = this.overlayTracker.Point is not null;
                Child.Focusable = IsDraggable;
            }
        }

        private ScreenPoint GetScreenPoint(PointerEventArgs eventArgs)
        {
            Point position = eventArgs.GetPosition(this);

            return new ScreenPoint(position.X, position.Y);
        }
    }
}
