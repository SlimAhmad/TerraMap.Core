// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Android.Views;
using Avalonia;
using Avalonia.Android;
using TerraMap.Avalonia.Android.Views.Bases;
using TerraMap.Avalonia.Views.Bases;

namespace TerraMap.Avalonia.Android
{
    /// <summary>
    /// Adds the native maps of TerraMap to an Avalonia app on Android.
    /// </summary>
    public static class AppBuilderExtensions
    {
        /// <summary>
        /// Lets the TerraMap controls show renderers that have an Android view, such as Mapbox.
        /// </summary>
        /// <param name="appBuilder">The builder of the app.</param>
        /// <returns>The same builder, so that calls can be chained.</returns>
        /// <exception cref="ArgumentNullException">Thrown when the builder is null.</exception>
        public static AppBuilder UseTerraMapAndroid(this AppBuilder appBuilder)
        {
            ArgumentNullException.ThrowIfNull(appBuilder);

            return appBuilder.AfterSetup(_ =>
                NativeMapBase.HandleFactory = (nativeMapBase, parent) =>
                    CreateHandle(nativeMapBase, (AndroidViewControlHandle)parent));
        }

        private static AndroidViewControlHandle CreateHandle(
            NativeMapBase nativeMapBase,
            AndroidViewControlHandle parent)
        {
            RaiseAvalonia((ViewGroup)parent.View);

            return new AndroidViewControlHandle(new NativeMapLayout(parent.View.Context, nativeMapBase));
        }

        /// <summary>
        /// Puts what Avalonia draws above the map. Both have a surface of their own, and Android
        /// otherwise shows the newer one on top. Views without a surface stay above both.
        /// </summary>
        private static void RaiseAvalonia(ViewGroup avaloniaView)
        {
            for (int index = 0; index < avaloniaView.ChildCount; index++)
            {
                if (avaloniaView.GetChildAt(index) is SurfaceView surfaceView)
                {
                    surfaceView.SetZOrderMediaOverlay(true);
                }
            }
        }
    }
}
