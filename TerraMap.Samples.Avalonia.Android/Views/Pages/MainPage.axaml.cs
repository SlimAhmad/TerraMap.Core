// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Avalonia.Controls;
using Microsoft.Maui.Devices;
using TerraMap.Samples.Avalonia.Android.Brokers.Maps;
using TerraMap.Samples.Avalonia.Views.Pages;
using TerraMap.Samples.Maui.Brokers.Locations;
using TerraMap.Samples.Maui.Brokers.Mapboxes;
using TerraMap.Samples.Maui.Brokers.Voices;

namespace TerraMap.Samples.Avalonia.Android.Views.Pages
{
    public partial class MainPage : UserControl
    {
        private readonly MapBroker mapBroker = new MapBroker();
        private readonly MapboxBroker mapboxBroker = new MapboxBroker(new PhoneVoiceBroker());

        public MainPage()
        {
            InitializeComponent();
            MapTab.Content = new MapPage(this.mapBroker);
            Tabs.SelectionChanged += (_, _) => ShowTripPage();
        }

        // The page asks for the location, so it is created when it is opened.
        private void ShowTripPage()
        {
            if (NavigationTab.IsSelected is false || NavigationTab.Content is not null)
            {
                return;
            }

            var tripPage = new TripPage(
                mapRenderer: this.mapBroker.CreateMapRenderer(),
                mapViewService: this.mapBroker.CreateMapViewService(),
                this.mapBroker.MapSourceId,
                locationBroker: new PhoneLocationBroker(),
                navigationBroker: this.mapboxBroker.CreateNavigationBroker(),
                placeBroker: this.mapboxBroker.CreatePlaceBroker(),
                isSimulationOnly: false);

            tripPage.TripChanged += (_, trip) => DeviceDisplay.Current.KeepScreenOn = trip.IsRunning;
            NavigationTab.Content = tripPage;
        }
    }
}
