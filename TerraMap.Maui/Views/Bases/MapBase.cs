// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using SkiaSharp.Views.Maui.Controls;
using TerraMap.Abstractions.Maps;
using TerraMap.Maui.Models.Bases;
using TerraMap.Rendering.Skia;

namespace TerraMap.Maui.Views.Bases
{
    /// <summary>
    /// Shows the map of any renderer that draws on a canvas. The user can drag the map, zoom with
    /// two fingers or the wheel, and tap features. The app owns the renderer and disposes it.
    /// </summary>
    public partial class MapBase : SKCanvasView
    {
        /// <summary>
        /// Defines the <see cref="Renderer"/> property.
        /// </summary>
        public static readonly BindableProperty RendererProperty = BindableProperty.Create(
            nameof(Renderer),
            typeof(ICanvasMapRenderer),
            typeof(MapBase),
            propertyChanged: (bindable, oldValue, newValue) => ((MapBase)bindable).ChangeRenderer(
                oldValue as ICanvasMapRenderer,
                newValue as ICanvasMapRenderer));

        /// <summary>
        /// Defines the <see cref="InitialCamera"/> property.
        /// </summary>
        public static readonly BindableProperty InitialCameraProperty =
            BindableProperty.Create(nameof(InitialCamera), typeof(MapCamera), typeof(MapBase));

        /// <summary>
        /// Defines the <see cref="Constraints"/> property.
        /// </summary>
        public static readonly BindableProperty ConstraintsProperty =
            BindableProperty.Create(nameof(Constraints), typeof(CameraConstraints), typeof(MapBase));

        public MapBase() =>
            EnableTouchEvents = true;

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
            get => (ICanvasMapRenderer)GetValue(RendererProperty);
            set => SetValue(RendererProperty, value);
        }

        /// <summary>
        /// Gets or sets where the map starts, or null for the whole world. Call the renderer to move the
        /// camera later.
        /// </summary>
        public MapCamera InitialCamera
        {
            get => (MapCamera)GetValue(InitialCameraProperty);
            set => SetValue(InitialCameraProperty, value);
        }

        /// <summary>
        /// Gets or sets the limits of the camera, or null for the limits of the renderer.
        /// They apply when the map starts.
        /// </summary>
        public CameraConstraints Constraints
        {
            get => (CameraConstraints)GetValue(ConstraintsProperty);
            set => SetValue(ConstraintsProperty, value);
        }

        private void ChangeRenderer(ICanvasMapRenderer oldRenderer, ICanvasMapRenderer newRenderer)
        {
            this.initializedRenderer = null;
            this.mapViewport = null;
            ShowFrame(newFrame: null);

            if (oldRenderer is not null)
            {
                oldRenderer.Invalidated -= OnInvalidated;
            }

            if (newRenderer is not null)
            {
                newRenderer.Invalidated += OnInvalidated;
            }
        }

        private void OnInvalidated(object sender, EventArgs eventArgs) =>
            Dispatcher.Dispatch(DrawFrames);

        private async ValueTask ReportFailureAsync(Func<ValueTask> function)
        {
            try
            {
                await function();
            }
            catch (Exception exception)
            {
                Failed?.Invoke(this, new MapFailedEventArgs(exception));
            }
        }
    }
}
