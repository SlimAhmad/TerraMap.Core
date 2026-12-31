// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Abstractions.Renderers.Exceptions;
using TerraMap.Maui.Models.Bases;

namespace TerraMap.Maui.Views.Bases
{
    /// <summary>
    /// Shows the map of a renderer that has its own view, such as Mapbox on Android. The package for
    /// the platform, such as <c>TerraMap.Maui.Android</c>, puts that view on the screen.
    /// </summary>
    public class NativeMapBase : View
    {
        /// <summary>
        /// Defines the <see cref="Renderer"/> property.
        /// </summary>
        public static readonly BindableProperty RendererProperty =
            BindableProperty.Create(nameof(Renderer), typeof(INativeMapRenderer), typeof(NativeMapBase),
                propertyChanged: (bindable, _, _) => ((NativeMapBase)bindable).UpdateViewport());

        /// <summary>
        /// Defines the <see cref="InitialCamera"/> property.
        /// </summary>
        public static readonly BindableProperty InitialCameraProperty =
            BindableProperty.Create(nameof(InitialCamera), typeof(MapCamera), typeof(NativeMapBase));

        /// <summary>
        /// Defines the <see cref="Constraints"/> property.
        /// </summary>
        public static readonly BindableProperty ConstraintsProperty =
            BindableProperty.Create(nameof(Constraints), typeof(CameraConstraints), typeof(NativeMapBase));

        private INativeMapRenderer initializedRenderer;
        private MapViewport currentMapViewport;
        private bool isStarted;
        private bool isConnectionMissing;
        private bool isWaitingToReconnect;

        /// <summary>
        /// Occurs when the map has its first size and camera.
        /// </summary>
        public event EventHandler Ready;

        /// <summary>
        /// Occurs when the renderer can't start, or can't follow the layout.
        /// </summary>
        public event EventHandler<MapFailedEventArgs> Failed;

        /// <summary>
        /// Gets or sets the renderer that draws the map. Use one renderer for each control. The app
        /// owns the renderer and disposes it.
        /// </summary>
        public INativeMapRenderer Renderer
        {
            get => (INativeMapRenderer)GetValue(RendererProperty);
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

        /// <summary>
        /// Gets or sets how long the control waits before it starts the map again, when the map couldn't
        /// start because the device has no internet.
        /// </summary>
        public TimeSpan ReconnectInterval { get; set; } = TimeSpan.FromSeconds(5);

        /// <inheritdoc />
        protected override void OnHandlerChanged()
        {
            base.OnHandlerChanged();
            UpdateViewport();
        }

        /// <inheritdoc />
        protected override void OnSizeAllocated(double width, double height)
        {
            base.OnSizeAllocated(width, height);
            UpdateViewport();
        }

        /// <inheritdoc />
        protected override void OnPropertyChanged(string propertyName = null)
        {
            base.OnPropertyChanged(propertyName);

            if (propertyName == nameof(Window) && Window is not null && this.isConnectionMissing)
            {
                UpdateViewport();
            }
        }

        private async void UpdateViewport()
        {
            INativeMapRenderer nativeMapRenderer = Renderer;

            if (nativeMapRenderer is null || Handler is null || Width <= 0 || Height <= 0)
            {
                return;
            }

            var mapViewport = new MapViewport
            {
                Width = Width,
                Height = Height,
                PixelRatio = Window?.DisplayDensity ?? 1
            };

            this.currentMapViewport = mapViewport;

            try
            {
                if (nativeMapRenderer == this.initializedRenderer)
                {
                    // A renderer that is still starting gets the new size afterwards, and one that
                    // couldn't start has no map to resize.
                    if (this.isStarted)
                    {
                        await nativeMapRenderer.ResizeAsync(mapViewport);
                    }

                    return;
                }

                this.initializedRenderer = nativeMapRenderer;
                this.isStarted = false;

                await nativeMapRenderer.InitializeAsync(new MapState
                {
                    Camera = InitialCamera ?? new MapCamera { Center = new Coordinate() },
                    Viewport = mapViewport,
                    Constraints = Constraints
                });

                if (nativeMapRenderer == this.initializedRenderer)
                {
                    this.isStarted = true;
                    this.isConnectionMissing = false;

                    if (this.currentMapViewport != mapViewport)
                    {
                        await nativeMapRenderer.ResizeAsync(this.currentMapViewport);
                    }
                }

                Ready?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception exception) when (exception is IMapRendererConnectionException
                && nativeMapRenderer == this.initializedRenderer)
            {
                ReportMissingConnection(exception);
                await StartAgainLaterAsync();
            }
            catch (Exception exception)
            {
                Failed?.Invoke(this, new MapFailedEventArgs(exception));
            }
        }

        // The app hears of a missing connection once, and not after every attempt.
        private void ReportMissingConnection(Exception exception)
        {
            this.initializedRenderer = null;

            if (this.isConnectionMissing is false)
            {
                this.isConnectionMissing = true;
                Failed?.Invoke(this, new MapFailedEventArgs(exception));
            }
        }

        private async Task StartAgainLaterAsync()
        {
            if (this.isWaitingToReconnect)
            {
                return;
            }

            this.isWaitingToReconnect = true;
            await Task.Delay(ReconnectInterval);
            this.isWaitingToReconnect = false;

            // A new size can have started the map again in the meantime, and a map that left the screen
            // waits until it comes back.
            if (this.initializedRenderer is null && Window is not null)
            {
                UpdateViewport();
            }
        }
    }
}
