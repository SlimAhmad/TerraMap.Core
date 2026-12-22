// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Android.App;
using Android.OS;
using AndroidX.AppCompat.App;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Mapbox.Android;
using TerraMap.Rendering.Mapbox.Models.Renderers;

namespace App
{
    [Activity(Label = "TerraMap", MainLauncher = true, Exported = true, Theme = "@style/Theme.AppCompat")]
    public class MainActivity : AppCompatActivity
    {
        private AndroidMapboxMapRenderer renderer;

        protected override async void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            var configuration = new MapboxMapRendererConfiguration();
            configuration.AccessToken = "pk.test";
            this.renderer = new AndroidMapboxMapRenderer(configuration, this);
            SetContentView(this.renderer.View);

            var abuja = new Coordinate
            {
                Latitude = 9.0765,
                Longitude = 7.3986
            };

            await this.renderer.InitializeAsync(new MapState
            {
                Camera = new MapCamera { Center = abuja, Zoom = 12 },
                Viewport = new MapViewport { Width = 400, Height = 800, PixelRatio = 1 }
            });

            await this.renderer.AddOrUpdateSourceAsync(new MapSource
            {
                Id = "places",
                Type = MapSourceType.Features,
                Features = [new MapFeature { Id = "abuja", Geometry = abuja }]
            });

            await this.renderer.AddOrUpdateLayerAsync(new MapLayer
            {
                Id = "places",
                SourceId = "places",
                Type = MapLayerType.Circle,
                IsVisible = true,
                MaximumZoom = 22
            });

            Console.WriteLine("TerraMap is ready.");
        }
    }
}
