// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Android.Content;
using Android.Views;
using Android.Widget;

namespace TerraMap.Avalonia.Android.Views.Bases
{
    /// <summary>
    /// Holds the Android view of a renderer in an Avalonia app.
    /// </summary>
    /// <remarks>
    /// Avalonia gives a new view a size of one pixel before it knows the layout. That is less than one
    /// device-independent pixel on most screens, and Mapbox ends the app if its size rounds to nothing.
    /// Avalonia also disposes the view that it hosts, but the app owns the view of the renderer.
    /// </remarks>
    internal sealed class NativeMapLayout : FrameLayout
    {
        private readonly View nativeView;
        private readonly float density;

        public NativeMapLayout(Context context, View nativeView)
            : base(context)
        {
            this.nativeView = nativeView;
            this.density = context.Resources.DisplayMetrics.Density;
            (nativeView.Parent as ViewGroup)?.RemoveView(nativeView);

            AddView(
                nativeView,
                new LayoutParams(
                    width: ViewGroup.LayoutParams.MatchParent,
                    height: ViewGroup.LayoutParams.MatchParent));
        }

        protected override void OnMeasure(int widthMeasureSpec, int heightMeasureSpec)
        {
            bool hasSize = MeasureSpec.GetSize(widthMeasureSpec) >= this.density
                && MeasureSpec.GetSize(heightMeasureSpec) >= this.density;

            this.nativeView.Visibility = hasSize ? ViewStates.Visible : ViewStates.Gone;
            base.OnMeasure(widthMeasureSpec, heightMeasureSpec);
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
