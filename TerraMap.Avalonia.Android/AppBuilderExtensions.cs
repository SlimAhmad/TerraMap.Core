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
using AndroidApplication = Android.App.Application;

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
            {
                var application = (AndroidApplication)AndroidApplication.Context;
                application.RegisterActivityLifecycleCallbacks(new SurfaceRaiser());

                NativeMapBase.HandleFactory = (nativeMapBase, parent) =>
                    CreateHandle(nativeMapBase, (AndroidViewControlHandle)parent);
            });
        }

        private static AndroidViewControlHandle CreateHandle(
            NativeMapBase nativeMapBase,
            AndroidViewControlHandle parent)
        {
            // Newer versions of Android listen here too, which helps views that came after the start.
            SurfaceRaiser.RaiseAvalonia((ViewGroup)parent.View);

            return new AndroidViewControlHandle(new NativeMapLayout(parent.View.Context, nativeMapBase));
        }
    }
}
