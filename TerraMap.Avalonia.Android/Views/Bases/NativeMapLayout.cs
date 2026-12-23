// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Android.Content;
using Android.Views;
using Android.Widget;
using Avalonia;
using TerraMap.Avalonia.Views.Bases;

namespace TerraMap.Avalonia.Android.Views.Bases
{
    /// <summary>
    /// Holds the Android view of a renderer in an Avalonia app.
    /// </summary>
    /// <remarks>
    /// Avalonia gives a new view a size of one pixel before it knows the layout. That is less than one
    /// device-independent pixel on most screens, and Mapbox ends the app if its size rounds to nothing.
    /// Avalonia also disposes the view that it hosts, but the app owns the view of the renderer.
    /// Android gives a touch to this view first, although the controls of Avalonia lie over the map. So
    /// the view refuses touches where a control covers the map, and Avalonia gets every touch anyway.
    /// </remarks>
    internal sealed class NativeMapLayout : FrameLayout
    {
        private readonly NativeMapBase nativeMapBase;
        private readonly View nativeView;
        private readonly float density;

        public NativeMapLayout(Context context, NativeMapBase nativeMapBase)
            : base(context)
        {
            this.nativeMapBase = nativeMapBase;
            this.nativeView = (View)nativeMapBase.Renderer.NativeView;
            this.density = context.Resources.DisplayMetrics.Density;
            (this.nativeView.Parent as ViewGroup)?.RemoveView(this.nativeView);

            AddView(
                this.nativeView,
                new LayoutParams(
                    width: ViewGroup.LayoutParams.MatchParent,
                    height: ViewGroup.LayoutParams.MatchParent));
        }

        public override bool DispatchTouchEvent(MotionEvent motionEvent)
        {
            bool isRefused = motionEvent.ActionMasked is MotionEventActions.Down && IsCovered(motionEvent);

            return isRefused is false && base.DispatchTouchEvent(motionEvent);
        }

        // Mouse wheels come here.
        public override bool DispatchGenericMotionEvent(MotionEvent motionEvent) =>
            IsCovered(motionEvent) is false && base.DispatchGenericMotionEvent(motionEvent);

        protected override void OnMeasure(int widthMeasureSpec, int heightMeasureSpec)
        {
            bool hasSize = MeasureSpec.GetSize(widthMeasureSpec) >= this.density
                && MeasureSpec.GetSize(heightMeasureSpec) >= this.density;

            this.nativeView.Visibility = hasSize ? ViewStates.Visible : ViewStates.Gone;
            base.OnMeasure(widthMeasureSpec, heightMeasureSpec);
        }

        private bool IsCovered(MotionEvent motionEvent)
        {
            return this.nativeMapBase.IsCoveredAt(new Point(
                x: motionEvent.GetX() / this.density,
                y: motionEvent.GetY() / this.density));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                RemoveView(this.nativeView);
            }

            base.Dispose(disposing);
        }
    }
}
