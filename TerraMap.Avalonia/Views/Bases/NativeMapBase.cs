// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.VisualTree;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Abstractions.Renderers.Exceptions;
using TerraMap.Avalonia.Models.Bases;

namespace TerraMap.Avalonia.Views.Bases
{
    /// <summary>
    /// Shows the map of a renderer that has its own view, such as Mapbox on Android. The package for
    /// the platform, such as <c>TerraMap.Avalonia.Android</c>, sets <see cref="HandleFactory"/>.
    /// The platform draws the map under Avalonia, and this control leaves a clear window for it. So the
    /// controls that come after it in a panel lie over the map, as they do with other renderers.
    /// </summary>
    public partial class NativeMapBase : NativeControlHost
    {
        /// <summary>
        /// Defines the <see cref="Renderer"/> property.
        /// </summary>
        public static readonly StyledProperty<INativeMapRenderer> RendererProperty =
            AvaloniaProperty.Register<NativeMapBase, INativeMapRenderer>(nameof(Renderer));

        /// <summary>
        /// Defines the <see cref="InitialCamera"/> property.
        /// </summary>
        public static readonly StyledProperty<MapCamera> InitialCameraProperty =
            AvaloniaProperty.Register<NativeMapBase, MapCamera>(nameof(InitialCamera));

        /// <summary>
        /// Defines the <see cref="Constraints"/> property.
        /// </summary>
        public static readonly StyledProperty<CameraConstraints> ConstraintsProperty =
            AvaloniaProperty.Register<NativeMapBase, CameraConstraints>(nameof(Constraints));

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
        /// Gets or sets how the app wraps the view of a renderer for Avalonia, or null if the
        /// platform can't show one. Set it once, when the app starts.
        /// </summary>
        public static Func<NativeMapBase, IPlatformHandle, IPlatformHandle> HandleFactory { get; set; }

        /// <summary>
        /// Gets or sets the renderer that draws the map. Set it before the control is on the screen,
        /// and use one renderer for each control. The app owns the renderer and disposes it.
        /// </summary>
        public INativeMapRenderer Renderer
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

        /// <summary>
        /// Gets or sets how long the control waits before it starts the map again, when the map couldn't
        /// start because the device has no internet.
        /// </summary>
        public TimeSpan ReconnectInterval { get; set; } = TimeSpan.FromSeconds(5);

        /// <summary>
        /// Tells whether another control lies over the map at a point of the map, and takes the
        /// touches there.
        /// </summary>
        public bool IsCoveredAt(Point point)
        {
            TopLevel topLevel = TopLevel.GetTopLevel(this);

            return topLevel is not null
                && this.TranslatePoint(point, topLevel) is Point topLevelPoint
                && topLevel.InputHitTest(topLevelPoint) != this;
        }

        /// <inheritdoc />
        public override void Render(DrawingContext context)
        {
            base.Render(context);
            context.Custom(new ClearWindowDrawOperation(new Rect(Bounds.Size)));
        }

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);

            if (change.Property == BoundsProperty)
            {
                UpdateViewport();
            }
        }

        /// <inheritdoc />
        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs eventArgs)
        {
            base.OnAttachedToVisualTree(eventArgs);
            FollowTransforms();

            if (this.isConnectionMissing)
            {
                UpdateViewport();
            }
        }

        /// <inheritdoc />
        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs eventArgs)
        {
            LeaveTransforms();
            base.OnDetachedFromVisualTree(eventArgs);
        }

        /// <inheritdoc />
        protected override IPlatformHandle CreateNativeControlCore(IPlatformHandle parent)
        {
            if (HandleFactory is not null && Renderer is not null)
            {
                return HandleFactory(this, parent);
            }

            return base.CreateNativeControlCore(parent);
        }

        /// <inheritdoc />
        protected override void DestroyNativeControlCore(IPlatformHandle control)
        {
            // The app owns the renderer, and Avalonia shows the same view again after a tab change.
            if (HandleFactory is null || Renderer is null)
            {
                base.DestroyNativeControlCore(control);
            }
        }

        private async void UpdateViewport()
        {
            INativeMapRenderer nativeMapRenderer = Renderer;

            if (nativeMapRenderer is null || Bounds.Width <= 0 || Bounds.Height <= 0)
            {
                return;
            }

            var mapViewport = new MapViewport
            {
                Width = Bounds.Width,
                Height = Bounds.Height,
                PixelRatio = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1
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
                ValidateHandleFactory();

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
            if (this.initializedRenderer is null && TopLevel.GetTopLevel(this) is not null)
            {
                UpdateViewport();
            }
        }

        private static void ValidateHandleFactory()
        {
            if (HandleFactory is null)
            {
                throw new NotSupportedException(
                    "Avalonia can't show the view of this renderer. Add the TerraMap package for the " +
                    "platform, such as TerraMap.Avalonia.Android, and call its method on the app builder.");
            }
        }
    }
}
