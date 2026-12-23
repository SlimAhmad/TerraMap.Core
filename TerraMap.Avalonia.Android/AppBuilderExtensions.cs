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
                NativeMapBase.HandleFactory = nativeView => CreateHandle((View)nativeView));
        }

        private static AndroidViewControlHandle CreateHandle(View nativeView) =>
            new AndroidViewControlHandle(new NativeMapLayout(nativeView.Context, nativeView));
    }
}
