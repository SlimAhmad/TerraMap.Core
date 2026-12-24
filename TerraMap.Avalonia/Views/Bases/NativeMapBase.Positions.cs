// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace TerraMap.Avalonia.Views.Bases
{
    // Avalonia places a native view again when the layout changes, but not when a transform moves the
    // controls around it. A page that slides in would leave the map where it was during the slide.
    public partial class NativeMapBase
    {
        private readonly List<Visual> followedVisuals = [];
        private readonly List<IMutableTransform> followedTransforms = [];
        private bool isWaitingToMove;

        private void FollowTransforms()
        {
            foreach (Visual visual in this.GetSelfAndVisualAncestors())
            {
                visual.PropertyChanged += OnFollowedVisualChanged;
                this.followedVisuals.Add(visual);
            }

            FollowMutableTransforms();
        }

        private void LeaveTransforms()
        {
            foreach (Visual visual in this.followedVisuals)
            {
                visual.PropertyChanged -= OnFollowedVisualChanged;
            }

            this.followedVisuals.Clear();
            LeaveMutableTransforms();
        }

        // An animation changes the values of a transform and keeps the transform itself.
        private void FollowMutableTransforms()
        {
            this.followedTransforms.AddRange(this.followedVisuals
                .Select(visual => visual.RenderTransform)
                    .OfType<IMutableTransform>());

            foreach (IMutableTransform mutableTransform in this.followedTransforms)
            {
                mutableTransform.Changed += OnFollowedTransformChanged;
            }
        }

        private void LeaveMutableTransforms()
        {
            foreach (IMutableTransform mutableTransform in this.followedTransforms)
            {
                mutableTransform.Changed -= OnFollowedTransformChanged;
            }

            this.followedTransforms.Clear();
        }

        private void OnFollowedVisualChanged(object sender, AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == RenderTransformProperty)
            {
                LeaveMutableTransforms();
                FollowMutableTransforms();
                MoveNativeView();
            }
        }

        private void OnFollowedTransformChanged(object sender, EventArgs eventArgs) =>
            MoveNativeView();

        // Several controls can move at once, and the view only has to move after the last of them.
        private void MoveNativeView()
        {
            if (this.isWaitingToMove)
            {
                return;
            }

            this.isWaitingToMove = true;

            Dispatcher.UIThread.Post(() =>
            {
                this.isWaitingToMove = false;

                if (this.IsAttachedToVisualTree())
                {
                    TryUpdateNativeControlPosition();
                }
            },
            DispatcherPriority.Render);
        }
    }
}
