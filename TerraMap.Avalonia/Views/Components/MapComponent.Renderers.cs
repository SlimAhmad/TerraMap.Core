// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Avalonia;
using TerraMap.Abstractions.Renderers;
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
            this.shownMapView = null;
            State = ComponentState.Loading;
            Attribution.Renderer = mapRenderer as ICanvasMapRenderer;
            AttributionPanel.IsVisible = Attribution.Renderer is not null;

            MapHost.Child = CreateMapBase(mapRenderer as ICanvasMapRenderer);
        }

        private MapBase CreateMapBase(ICanvasMapRenderer canvasMapRenderer)
        {
            var mapBase = new MapBase();
            mapBase.Bind(MapBase.InitialCameraProperty, this.GetObservable(InitialCameraProperty));
            mapBase.Bind(MapBase.ConstraintsProperty, this.GetObservable(ConstraintsProperty));
            mapBase.Ready += OnMapBaseReady;
            mapBase.Renderer = canvasMapRenderer;

            return mapBase;
        }

        private void OnMapBaseReady(object sender, EventArgs eventArgs)
        {
            if (sender == MapHost.Child)
            {
                this.startedRenderer = Renderer;
                ShowTiles();
            }
        }
    }
}
