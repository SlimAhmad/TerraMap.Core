// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using Microsoft.Maui.Controls;
using TerraMap.Rendering.Skia;

namespace TerraMap.Maui.Views.Bases
{
    /// <summary>
    /// Shows the credits of the layers on the screen. Most map providers require them, so put this
    /// control over a corner of the map.
    /// </summary>
    public class MapAttributionBase : Label
    {
        /// <summary>
        /// Defines the <see cref="Renderer"/> property.
        /// </summary>
        public static readonly BindableProperty RendererProperty = BindableProperty.Create(
            nameof(Renderer),
            typeof(ICanvasMapRenderer),
            typeof(MapAttributionBase),
            propertyChanged: (bindable, oldValue, newValue) => ((MapAttributionBase)bindable).ChangeRenderer(
                oldValue as ICanvasMapRenderer,
                newValue as ICanvasMapRenderer));

        /// <summary>
        /// Gets or sets the renderer of the map.
        /// </summary>
        public ICanvasMapRenderer Renderer
        {
            get => (ICanvasMapRenderer)GetValue(RendererProperty);
            set => SetValue(RendererProperty, value);
        }

        private void ChangeRenderer(ICanvasMapRenderer oldRenderer, ICanvasMapRenderer newRenderer)
        {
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
            Dispatcher.Dispatch(UpdateText);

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
