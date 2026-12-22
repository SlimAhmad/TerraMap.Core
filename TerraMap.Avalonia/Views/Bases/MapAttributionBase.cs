// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using TerraMap.Rendering.Raster;
using TerraMap.Rendering.Skia;

namespace TerraMap.Avalonia.Views.Bases
{
    /// <summary>
    /// Shows the credits of the layers on the screen. Most map providers require them, so put this
    /// control over a corner of the map.
    /// </summary>
    public class MapAttributionBase : TextBlock
    {
        /// <summary>
        /// Defines the <see cref="Renderer"/> property.
        /// </summary>
        public static readonly StyledProperty<ICanvasMapRenderer> RendererProperty =
            AvaloniaProperty.Register<MapAttributionBase, ICanvasMapRenderer>(nameof(Renderer));

        /// <summary>
        /// Gets or sets the renderer of the map.
        /// </summary>
        public ICanvasMapRenderer Renderer
        {
            get => GetValue(RendererProperty);
            set => SetValue(RendererProperty, value);
        }

        /// <inheritdoc />
        protected override Type StyleKeyOverride => typeof(TextBlock);

        /// <inheritdoc />
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);

            if (change.Property == RendererProperty)
            {
                Unsubscribe(change.GetOldValue<ICanvasMapRenderer>());
                Subscribe(change.GetNewValue<ICanvasMapRenderer>());
            }
        }

        private void Subscribe(ICanvasMapRenderer canvasMapRenderer)
        {
            if (canvasMapRenderer is not null)
            {
                canvasMapRenderer.Invalidated += OnInvalidated;
            }
        }

        private void Unsubscribe(ICanvasMapRenderer canvasMapRenderer)
        {
            if (canvasMapRenderer is not null)
            {
                canvasMapRenderer.Invalidated -= OnInvalidated;
            }
        }

        private void OnInvalidated(object sender, EventArgs eventArgs) =>
            Dispatcher.UIThread.Post(UpdateText, DispatcherPriority.Background);

        private async void UpdateText()
        {
            if (Renderer is ICanvasMapRenderer canvasMapRenderer)
            {
                try
                {
                    List<string> attributions = await canvasMapRenderer.RetrieveAttributionsAsync();
                    Text = string.Join(" | ", attributions);
                }
                catch (Exception)
                {
                    // The renderer has logged the failure. The last known credits stay visible.
                }
            }
        }
    }
}
