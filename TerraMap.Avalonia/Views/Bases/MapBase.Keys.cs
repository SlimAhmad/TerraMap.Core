// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Threading.Tasks;
using Avalonia.Input;
using TerraMap.Rendering.Skia;

namespace TerraMap.Avalonia.Views.Bases
{
    public partial class MapBase
    {
        private const double KeyPanDistance = 100;

        /// <inheritdoc />
        protected override async void OnKeyDown(KeyEventArgs eventArgs)
        {
            base.OnKeyDown(eventArgs);

            if (this.initializedRenderer is ICanvasMapRenderer canvasMapRenderer
                && FindKeyAction(eventArgs, canvasMapRenderer) is Func<ValueTask> keyAction)
            {
                eventArgs.Handled = true;
                await ReportFailureAsync(keyAction);
            }
        }

        private Func<ValueTask> FindKeyAction(KeyEventArgs eventArgs, ICanvasMapRenderer canvasMapRenderer)
        {
            return eventArgs.Key switch
            {
                Key.Left => () => canvasMapRenderer.PanAsync(KeyPanDistance, 0),
                Key.Right => () => canvasMapRenderer.PanAsync(-KeyPanDistance, 0),
                Key.Up => () => canvasMapRenderer.PanAsync(0, KeyPanDistance),
                Key.Down => () => canvasMapRenderer.PanAsync(0, -KeyPanDistance),
                _ => null
            };
        }
    }
}
