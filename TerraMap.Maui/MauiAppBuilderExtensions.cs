// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Maui.Hosting;
using SkiaSharp.Views.Maui.Controls.Hosting;
using TerraMap.Core.Models.Configurations;
using TerraMap.Views;

namespace TerraMap.Maui
{
    /// <summary>
    /// Adds TerraMap to a .NET MAUI app.
    /// </summary>
    public static class MauiAppBuilderExtensions
    {
        /// <summary>
        /// Adds the TerraMap controls to the app, and registers TerraMap in its services.
        /// </summary>
        /// <param name="mauiAppBuilder">The builder of the app.</param>
        /// <param name="terraMapConfiguration">The providers and settings to use.</param>
        /// <returns>The same builder, so that calls can be chained.</returns>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        public static MauiAppBuilder UseTerraMap(
            this MauiAppBuilder mauiAppBuilder,
            TerraMapConfiguration terraMapConfiguration)
        {
            ArgumentNullException.ThrowIfNull(mauiAppBuilder);
            mauiAppBuilder.UseSkiaSharp();
            mauiAppBuilder.Services.AddTerraMap(terraMapConfiguration);

            return mauiAppBuilder;
        }

        /// <summary>
        /// Adds TerraMap as the other method does, with settings that are made when the app first needs
        /// them. They already have the logs of the app.
        /// </summary>
        /// <param name="mauiAppBuilder">The builder of the app.</param>
        /// <param name="configureTerraMap">Sets the providers and settings to use.</param>
        /// <returns>The same builder, so that calls can be chained.</returns>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        public static MauiAppBuilder UseTerraMap(
            this MauiAppBuilder mauiAppBuilder,
            Action<TerraMapConfiguration> configureTerraMap)
        {
            ArgumentNullException.ThrowIfNull(mauiAppBuilder);
            mauiAppBuilder.UseSkiaSharp();
            mauiAppBuilder.Services.AddTerraMap(configureTerraMap);

            return mauiAppBuilder;
        }
    }
}
