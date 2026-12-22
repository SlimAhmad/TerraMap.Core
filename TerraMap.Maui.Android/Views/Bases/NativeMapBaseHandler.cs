// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Android.Views;
using Android.Widget;
using Microsoft.Maui;
using Microsoft.Maui.Handlers;
using TerraMap.Maui.Views.Bases;

namespace TerraMap.Maui.Android.Views.Bases
{
    /// <summary>
    /// Puts the Android view of a renderer in the layout of a <see cref="NativeMapBase"/>.
    /// </summary>
    internal class NativeMapBaseHandler : ViewHandler<NativeMapBase, FrameLayout>
    {
        private static readonly IPropertyMapper<NativeMapBase, NativeMapBaseHandler> propertyMapper =
            new PropertyMapper<NativeMapBase, NativeMapBaseHandler>(ViewMapper)
            {
                [nameof(NativeMapBase.Renderer)] = ShowRenderer
            };

        public NativeMapBaseHandler()
            : base(propertyMapper)
        { }

        protected override FrameLayout CreatePlatformView() =>
            new FrameLayout(Context);

        protected override void DisconnectHandler(FrameLayout platformView)
        {
            // The app owns the renderer, so its view must outlive this layout.
            platformView.RemoveAllViews();
            base.DisconnectHandler(platformView);
        }

        private static void ShowRenderer(NativeMapBaseHandler handler, NativeMapBase nativeMapBase)
        {
            handler.PlatformView.RemoveAllViews();

            if (nativeMapBase.Renderer?.NativeView is View nativeView)
            {
                (nativeView.Parent as ViewGroup)?.RemoveView(nativeView);

                handler.PlatformView.AddView(
                    nativeView,
                    new FrameLayout.LayoutParams(
                        width: ViewGroup.LayoutParams.MatchParent,
                        height: ViewGroup.LayoutParams.MatchParent));
            }
        }
    }
}
