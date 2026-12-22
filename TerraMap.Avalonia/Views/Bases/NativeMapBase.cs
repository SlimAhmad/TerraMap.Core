// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Avalonia.Models.Bases;

namespace TerraMap.Avalonia.Views.Bases
{
    /// <summary>
    /// Shows the map of a renderer that has its own view, such as Mapbox on Android. The package for
    /// the platform, such as <c>TerraMap.Avalonia.Android</c>, sets <see cref="HandleFactory"/>.
    /// The platform draws the map above all Avalonia controls in the same place.
    /// </summary>
    public class NativeMapBase : NativeControlHost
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
        public static Func<object, IPlatformHandle> HandleFactory { get; set; }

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
        /// Gets or sets where the map starts. Call the renderer to move the camera later.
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
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);

            if (change.Property == BoundsProperty)
            {
                UpdateViewport();
            }
        }

        /// <inheritdoc />
        protected override IPlatformHandle CreateNativeControlCore(IPlatformHandle parent)
        {
            return base.CreateNativeControlCore(parent);
        }

        /// <inheritdoc />
        protected override void DestroyNativeControlCore(IPlatformHandle control)
        {
        }

        private async void UpdateViewport()
        {
        }
    }
}
