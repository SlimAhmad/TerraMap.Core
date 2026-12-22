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
        public static readonly StyledProperty<IRasterMapRenderer> RendererProperty =
            AvaloniaProperty.Register<MapAttributionBase, IRasterMapRenderer>(nameof(Renderer));

        /// <summary>
        /// Gets or sets the renderer of the map.
        /// </summary>
        public IRasterMapRenderer Renderer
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
                Unsubscribe(change.GetOldValue<IRasterMapRenderer>());
                Subscribe(change.GetNewValue<IRasterMapRenderer>());
            }
        }

        private void Subscribe(IRasterMapRenderer rasterMapRenderer)
        {
            if (rasterMapRenderer is not null)
            {
                rasterMapRenderer.Invalidated += OnInvalidated;
            }
        }

        private void Unsubscribe(IRasterMapRenderer rasterMapRenderer)
        {
            if (rasterMapRenderer is not null)
            {
                rasterMapRenderer.Invalidated -= OnInvalidated;
            }
        }

        private void OnInvalidated(object sender, EventArgs eventArgs) =>
            Dispatcher.UIThread.Post(UpdateText, DispatcherPriority.Background);

        private async void UpdateText()
        {
            if (Renderer is IRasterMapRenderer rasterMapRenderer)
            {
                try
                {
                    List<string> attributions = await rasterMapRenderer.RetrieveAttributionsAsync();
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
