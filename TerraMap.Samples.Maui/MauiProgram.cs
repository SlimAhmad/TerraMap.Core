// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.IO;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;
using Microsoft.Maui.Storage;
using TerraMap.Core.Models.Configurations;
using TerraMap.Maui;
using TerraMap.Maui.Android;
using TerraMap.Providers.OpenStreetMap;
using TerraMap.Providers.OpenStreetMap.Models.Configurations;
using TerraMap.Samples.Maui.Brokers.Maps;
using TerraMap.Samples.Maui.Views.Pages;

namespace TerraMap.Samples.Maui
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var openStreetMapConfiguration = new OpenStreetMapConfiguration();

            openStreetMapConfiguration.UserAgent =
                "TerraMapSample/0.1 (+https://github.com/SlimAhmad/TerraMap.Core)";

            MauiAppBuilder mauiAppBuilder = MauiApp.CreateBuilder();

            mauiAppBuilder.UseMauiApp<App>()
                .UseTerraMap(new TerraMapConfiguration
                {
                    TileProvider = new OpenStreetMapTileProvider(openStreetMapConfiguration),
                    TileStorageFilePath = Path.Combine(FileSystem.CacheDirectory, "tiles.db")
                })
                    .UseTerraMapAndroid();

            mauiAppBuilder.Services.AddSingleton<MapBroker>();
            mauiAppBuilder.Services.AddTransient<MapPage>();

            return mauiAppBuilder.Build();
        }
    }
}
