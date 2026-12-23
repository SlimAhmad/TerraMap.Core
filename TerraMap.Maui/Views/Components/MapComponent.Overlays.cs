// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using Microsoft.Maui.Controls;
using TerraMap.Abstractions.Renderers;
using TerraMap.Maui.Views.Bases;

namespace TerraMap.Maui.Views.Components
{
    public partial class MapComponent
    {
        private readonly List<OverlayBase> overlays = new List<OverlayBase>();

        private void FollowOverlays()
        {
            DescendantAdded += OnDescendantAdded;
            DescendantRemoved += OnDescendantRemoved;
        }

        private void OnDescendantAdded(object sender, ElementEventArgs eventArgs)
        {
            if (eventArgs.Element is OverlayBase overlayBase)
            {
                this.overlays.Add(overlayBase);
                overlayBase.Renderer = this.startedRenderer as IOverlayMapRenderer;
            }
        }

        private void OnDescendantRemoved(object sender, ElementEventArgs eventArgs)
        {
            if (eventArgs.Element is OverlayBase overlayBase && this.overlays.Remove(overlayBase))
            {
                overlayBase.Renderer = null;
            }
        }

        private void ShowRendererToOverlays()
        {
            foreach (OverlayBase overlayBase in this.overlays)
            {
                overlayBase.Renderer = this.startedRenderer as IOverlayMapRenderer;
            }
        }
    }
}
