// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Android.App;
using Android.OS;
using TerraMap.Providers.Mapbox.Android;
using TerraMap.Providers.Mapbox.Android.Models.Configurations;

namespace App
{
    [Activity(Label = "TerraMap Mapbox providers", MainLauncher = true)]
    public class MainActivity : Activity
    {
        private MapboxAndroidProviders mapboxAndroidProviders;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            this.mapboxAndroidProviders = new MapboxAndroidProviders(
                new MapboxAndroidConfiguration { AccessToken = "pk.test" },
                context: this);

            Title = this.mapboxAndroidProviders.NavigationProvider.Name;
        }

        protected override void OnDestroy()
        {
            this.mapboxAndroidProviders.Dispose();
            base.OnDestroy();
        }
    }
}
