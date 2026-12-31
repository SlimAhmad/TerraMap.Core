// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using TerraMap.Abstractions.Maps;
using TerraMap.Avalonia.Models.Bases;
using TerraMap.Rendering.Skia;

namespace TerraMap.Avalonia.Views.Bases
{
    /// <summary>
    /// Shows the map of any renderer that draws on a canvas. The user can drag the map, zoom with
    /// the wheel and tap features. The app owns the renderer and disposes it.
    /// </summary>
    public partial class MapBase : Control
    {
        /// <summary>
        /// Defines the <see cref="Renderer"/> property.
        /// </summary>
        public static readonly StyledProperty<ICanvasMapRenderer> RendererProperty =
            AvaloniaProperty.Register<MapBase, ICanvasMapRenderer>(nameof(Renderer));

        /// <summary>
        /// Defines the <see cref="InitialCamera"/> property.
        /// </summary>
        public static readonly StyledProperty<MapCamera> InitialCameraProperty =
            AvaloniaProperty.Register<MapBase, MapCamera>(nameof(InitialCamera));

        /// <summary>
        /// Defines the <see cref="Constraints"/> property.
        /// </summary>
        public static readonly StyledProperty<CameraConstraints> ConstraintsProperty =
            AvaloniaProperty.Register<MapBase, CameraConstraints>(nameof(Constraints));

        private ICanvasMapRenderer initializedRenderer;
        private TopLevel topLevel;

        public MapBase()
        {
            ClipToBounds = true;
            Focusable = true;
        }

        /// <summary>
        /// Occurs when the map has its first size and camera.
        /// </summary>
        public event EventHandler Ready;

        /// <summary>
        /// Occurs when the renderer can't draw, or can't follow the user or the layout.
        /// It's always raised on the UI thread.
        /// </summary>
        public event EventHandler<MapFailedEventArgs> Failed;

        /// <summary>
        /// Gets or sets the renderer that draws the map. Use one renderer for each control.
        /// </summary>
        public ICanvasMapRenderer Renderer
        {
            get => GetValue(RendererProperty);
            set => SetValue(RendererProperty, value);
        }

        /// <summary>
        /// Gets or sets where the map starts, or null for the whole world. Call the renderer to move the
        /// camera later.
        /// </summary>
        public MapCamera InitialCamera
        {
            get => GetValue(InitialCameraProperty);
            set => SetValue(InitialCameraProperty, value);
        }

        /// <summary>
        /// Gets or sets the limits of the camera, or null for the limits of the renderer.
        /// They apply when the map starts.
        /// </summary>
        public CameraConstraints Constraints
        {
            get => GetValue(ConstraintsProperty);
            set => SetValue(ConstraintsProperty, value);
        }

        /// <inheritdoc />
        public override void Render(DrawingContext context)
        {
            if (this.initializedRenderer is not null)
            {
                context.Custom(new MapDrawOperation(
                    bounds: new Rect(Bounds.Size),
                    canvasMapRenderer: this.initializedRenderer,
                    reportFailure: ReportFailure));
            }
        }

        /// <inheritdoc />
        protected override AutomationPeer OnCreateAutomationPeer() =>
            new MapAutomationPeer(this);

        /// <inheritdoc />
        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs eventArgs)
        {
            base.OnAttachedToVisualTree(eventArgs);
            this.topLevel = TopLevel.GetTopLevel(this);
            this.topLevel.ScalingChanged += OnScalingChanged;
            AttachRenderer(Renderer);
        }

        /// <inheritdoc />
        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs eventArgs)
        {
            this.topLevel.ScalingChanged -= OnScalingChanged;
            this.topLevel = null;
            DetachRenderer(Renderer);
            base.OnDetachedFromVisualTree(eventArgs);
        }

        /// <inheritdoc />
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);

            if (change.Property == BoundsProperty)
            {
                UpdateViewport();
            }
            else if (change.Property == RendererProperty && this.topLevel is not null)
            {
                DetachRenderer(change.GetOldValue<ICanvasMapRenderer>());
                AttachRenderer(change.GetNewValue<ICanvasMapRenderer>());
                InvalidateVisual();
            }
        }

        private void AttachRenderer(ICanvasMapRenderer canvasMapRenderer)
        {
            if (canvasMapRenderer is not null)
            {
                canvasMapRenderer.Invalidated += OnInvalidated;
                UpdateViewport();
            }
        }

        private void DetachRenderer(ICanvasMapRenderer canvasMapRenderer)
        {
            if (canvasMapRenderer is not null)
            {
                canvasMapRenderer.Invalidated -= OnInvalidated;
            }
        }

        private void OnScalingChanged(object sender, EventArgs eventArgs) =>
            UpdateViewport();

        private void OnInvalidated(object sender, EventArgs eventArgs) =>
            Dispatcher.UIThread.Post(InvalidateVisual, DispatcherPriority.Render);
    }
}
