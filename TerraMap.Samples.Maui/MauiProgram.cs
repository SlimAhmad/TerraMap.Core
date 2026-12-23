// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.IO;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;
using Microsoft.Maui.Storage;
using TerraMap.Abstractions.VoiceInstructions;
using TerraMap.Core.Models.Configurations;
using TerraMap.Maui;
using TerraMap.Maui.Android;
using TerraMap.Providers.OpenStreetMap;
using TerraMap.Providers.OpenStreetMap.Models.Configurations;
using TerraMap.Samples.Maui.Brokers.Locations;
using TerraMap.Samples.Maui.Brokers.Mapboxes;
using TerraMap.Samples.Maui.Brokers.Maps;
using TerraMap.Samples.Maui.Brokers.Voices;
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
            mauiAppBuilder.Services.AddSingleton<PhoneLocationBroker>();
            mauiAppBuilder.Services.AddSingleton<IVoiceProvider, PhoneVoiceBroker>();
            mauiAppBuilder.Services.AddSingleton<MapboxBroker>();

            mauiAppBuilder.Services.AddSingleton(serviceProvider =>
                serviceProvider.GetRequiredService<MapboxBroker>().CreateNavigationBroker());

            mauiAppBuilder.Services.AddSingleton(serviceProvider =>
                serviceProvider.GetRequiredService<MapboxBroker>().CreatePlaceBroker());

            mauiAppBuilder.Services.AddTransient<MapPage>();
            mauiAppBuilder.Services.AddTransient<TripPage>();

            return mauiAppBuilder.Build();
        }
    }
}
