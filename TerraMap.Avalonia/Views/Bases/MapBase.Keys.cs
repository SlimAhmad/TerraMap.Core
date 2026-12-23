// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Threading.Tasks;
using Avalonia.Input;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Skia;

namespace TerraMap.Avalonia.Views.Bases
{
    public partial class MapBase
    {
        private const double KeyPanDistance = 100;
        private const double KeyZoomChange = 1;

        /// <inheritdoc />
        protected override async void OnKeyDown(KeyEventArgs eventArgs)
        {
            base.OnKeyDown(eventArgs);

            bool isShortcut = (eventArgs.KeyModifiers & ~KeyModifiers.Shift) != KeyModifiers.None;

            if (!isShortcut
                && this.initializedRenderer is ICanvasMapRenderer canvasMapRenderer
                && FindKeyAction(eventArgs, canvasMapRenderer) is Func<ValueTask> keyAction)
            {
                eventArgs.Handled = true;
                await ReportFailureAsync(keyAction);
            }
        }

        private Func<ValueTask> FindKeyAction(KeyEventArgs eventArgs, ICanvasMapRenderer canvasMapRenderer)
        {
            var center = new ScreenPoint(Bounds.Width / 2, Bounds.Height / 2);

            return eventArgs.Key switch
            {
                Key.Left => () => canvasMapRenderer.PanAsync(KeyPanDistance, 0),
                Key.Right => () => canvasMapRenderer.PanAsync(-KeyPanDistance, 0),
                Key.Up => () => canvasMapRenderer.PanAsync(0, KeyPanDistance),
                Key.Down => () => canvasMapRenderer.PanAsync(0, -KeyPanDistance),
                Key.OemPlus or Key.Add => () => canvasMapRenderer.ZoomAsync(center, KeyZoomChange),
                Key.OemMinus or Key.Subtract => () => canvasMapRenderer.ZoomAsync(center, -KeyZoomChange),
                _ => null
            };
        }
    }
}
