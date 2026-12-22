// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Maui.Hosting;
using TerraMap.Maui.Android.Views.Bases;
using TerraMap.Maui.Views.Bases;

namespace TerraMap.Maui.Android
{
    /// <summary>
    /// Adds the native maps of TerraMap to a .NET MAUI app on Android.
    /// </summary>
    public static class MauiAppBuilderExtensions
    {
        /// <summary>
        /// Lets the TerraMap controls show renderers that have an Android view, such as Mapbox.
        /// </summary>
        /// <param name="mauiAppBuilder">The builder of the app.</param>
        /// <returns>The same builder, so that calls can be chained.</returns>
        /// <exception cref="ArgumentNullException">Thrown when the builder is null.</exception>
        public static MauiAppBuilder UseTerraMapAndroid(this MauiAppBuilder mauiAppBuilder)
        {
            ArgumentNullException.ThrowIfNull(mauiAppBuilder);

            return mauiAppBuilder.ConfigureMauiHandlers(mauiHandlers =>
                mauiHandlers.AddHandler<NativeMapBase, NativeMapBaseHandler>());
        }
    }
}
