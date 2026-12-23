// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Maui.Controls;
using TerraMap.Abstractions.Renderers;
using TerraMap.Abstractions.Renderers.Exceptions;
using TerraMap.Maui.Models.Bases;
using TerraMap.Maui.Views.Bases;
using TerraMap.Rendering.Skia;
using TerraMap.Views.Models.Components;

namespace TerraMap.Maui.Views.Components
{
    public partial class MapComponent
    {
        private void ShowRenderer()
        {
            this.startedRenderer = null;
            ShowRendererToOverlays();
            this.shownMapView = null;
            ShowState(ComponentState.Loading);
            Attribution.Renderer = Renderer as ICanvasMapRenderer;
            Attribution.IsVisible = Attribution.Renderer is not null;

            MapHost.Content = Renderer switch
            {
                ICanvasMapRenderer canvasMapRenderer => CreateMapBase(canvasMapRenderer),
                INativeMapRenderer nativeMapRenderer => CreateNativeMapBase(nativeMapRenderer),
                _ => null
            };

            if (Renderer is not null && MapHost.Content is null)
            {
                ReportFailure(new NotSupportedException(
                    $"The renderer '{Renderer.Name}' can't draw in a .NET MAUI control."));
            }
        }

        private MapBase CreateMapBase(ICanvasMapRenderer canvasMapRenderer)
        {
            var mapBase = new MapBase();
            BindToComponent(mapBase, MapBase.InitialCameraProperty, nameof(InitialCamera));
            BindToComponent(mapBase, MapBase.ConstraintsProperty, nameof(Constraints));
            BindToComponent(mapBase, SemanticProperties.DescriptionProperty, nameof(MapDescription));
            mapBase.Ready += OnMapBaseReady;
            mapBase.Failed += OnMapBaseFailed;
            mapBase.Renderer = canvasMapRenderer;

            return mapBase;
        }

        private NativeMapBase CreateNativeMapBase(INativeMapRenderer nativeMapRenderer)
        {
            var nativeMapBase = new NativeMapBase();
            BindToComponent(nativeMapBase, NativeMapBase.InitialCameraProperty, nameof(InitialCamera));
            BindToComponent(nativeMapBase, NativeMapBase.ConstraintsProperty, nameof(Constraints));
            BindToComponent(nativeMapBase, SemanticProperties.DescriptionProperty, nameof(MapDescription));
            nativeMapBase.Ready += OnMapBaseReady;
            nativeMapBase.Failed += OnMapBaseFailed;
            nativeMapBase.Renderer = nativeMapRenderer;

            return nativeMapBase;
        }

        private void BindToComponent(View mapView, BindableProperty bindableProperty, string propertyName) =>
            mapView.SetBinding(bindableProperty, new Binding(propertyName, source: this));

        private void OnMapBaseReady(object sender, EventArgs eventArgs)
        {
            if (sender == MapHost.Content)
            {
                this.startedRenderer = Renderer;
                ShowRendererToOverlays();
                ShowTiles();
            }
        }

        private void OnMapBaseFailed(object sender, MapFailedEventArgs eventArgs)
        {
            if (sender == MapHost.Content)
            {
                ReportFailure(eventArgs.Exception);
            }
        }

        private void ReportFailure(Exception exception)
        {
            Error.Text = exception is IMapRendererConnectionException ? ConnectionErrorText : ErrorText;

            if (State is ComponentState.Loading)
            {
                ShowState(ComponentState.Error);
            }

            Failed?.Invoke(this, new MapFailedEventArgs(exception));
        }
    }
}
