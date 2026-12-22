// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Android.App;
using Android.OS;
using AndroidX.AppCompat.App;
using Com.Mapbox.Common;
using Com.Mapbox.Maps;
using Com.Mapbox.Navigation.Base.Options;
using Com.Mapbox.Navigation.Core;
using Com.Mapbox.Search;

namespace App
{
    [Activity(Label = "TerraMap", MainLauncher = true, Exported = true, Theme = "@style/Theme.AppCompat")]
    public class MainActivity : AppCompatActivity
    {
        private MapboxNavigation mapboxNavigation;
        private ISearchEngine searchEngine;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            MapboxOptions.AccessToken = "pk.test";
            SetContentView(new MapView(this));

            NavigationOptions navigationOptions = new NavigationOptions.Builder(this).Build();
            this.mapboxNavigation = MapboxNavigationProvider.Create(navigationOptions);

            this.searchEngine = ISearchEngine.CreateSearchEngineWithBuiltInDataProviders(
                new SearchEngineSettings());
        }
    }
}
