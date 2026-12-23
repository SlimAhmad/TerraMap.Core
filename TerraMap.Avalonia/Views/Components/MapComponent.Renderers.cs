// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using TerraMap.Abstractions.Renderers;
using TerraMap.Abstractions.Renderers.Exceptions;
using TerraMap.Avalonia.Models.Bases;
using TerraMap.Avalonia.Views.Bases;
using TerraMap.Rendering.Skia;
using TerraMap.Views.Models.Components;

namespace TerraMap.Avalonia.Views.Components
{
    public partial class MapComponent
    {
        private void ShowRenderer(IMapRenderer mapRenderer)
        {
            this.startedRenderer = null;
            SetValue(OverlayBase.RendererProperty, null);
            this.shownMapView = null;
            State = ComponentState.Loading;
            Attribution.Renderer = mapRenderer as ICanvasMapRenderer;
            AttributionPanel.IsVisible = Attribution.Renderer is not null;

            MapHost.Child = mapRenderer switch
            {
                null => null,
                ICanvasMapRenderer canvasMapRenderer => CreateMapBase(canvasMapRenderer),
                INativeMapRenderer nativeMapRenderer => CreateNativeMapBase(nativeMapRenderer),
                _ => CreateNoMapBase(mapRenderer)
            };
        }

        private MapBase CreateMapBase(ICanvasMapRenderer canvasMapRenderer)
        {
            var mapBase = new MapBase();
            mapBase.Bind(MapBase.InitialCameraProperty, this.GetObservable(InitialCameraProperty));
            mapBase.Bind(MapBase.ConstraintsProperty, this.GetObservable(ConstraintsProperty));
            mapBase.Bind(AutomationProperties.NameProperty, this.GetObservable(AutomationProperties.NameProperty));
            mapBase.Ready += OnMapBaseReady;
            mapBase.Failed += OnMapBaseFailed;
            mapBase.Renderer = canvasMapRenderer;

            return mapBase;
        }

        private NativeMapBase CreateNativeMapBase(INativeMapRenderer nativeMapRenderer)
        {
            var nativeMapBase = new NativeMapBase();
            nativeMapBase.Bind(NativeMapBase.InitialCameraProperty, this.GetObservable(InitialCameraProperty));
            nativeMapBase.Bind(NativeMapBase.ConstraintsProperty, this.GetObservable(ConstraintsProperty));

            nativeMapBase.Bind(
                AutomationProperties.NameProperty,
                this.GetObservable(AutomationProperties.NameProperty));

            nativeMapBase.Ready += OnMapBaseReady;
            nativeMapBase.Failed += OnMapBaseFailed;
            nativeMapBase.Renderer = nativeMapRenderer;

            return nativeMapBase;
        }

        private Control CreateNoMapBase(IMapRenderer mapRenderer)
        {
            ReportFailure(new NotSupportedException(
                $"The renderer '{mapRenderer.Name}' can't draw in an Avalonia control."));

            return null;
        }

        private void OnMapBaseReady(object sender, EventArgs eventArgs)
        {
            if (sender == MapHost.Child)
            {
                this.startedRenderer = Renderer;
                SetValue(OverlayBase.RendererProperty, Renderer as IOverlayMapRenderer);
                ShowTiles();
            }
        }

        private void OnMapBaseFailed(object sender, MapFailedEventArgs eventArgs)
        {
            if (sender == MapHost.Child)
            {
                ReportFailure(eventArgs.Exception);
            }
        }

        private void ReportFailure(Exception exception)
        {
            Error.Text = exception is IMapRendererConnectionException ? ConnectionErrorText : ErrorText;

            if (State is ComponentState.Loading)
            {
                State = ComponentState.Error;
            }

            Failed?.Invoke(this, new MapFailedEventArgs(exception));
        }
    }
}
