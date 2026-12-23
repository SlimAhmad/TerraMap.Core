// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Samples.Avalonia.Brokers.Navigations;
using TerraMap.Samples.Avalonia.Models.Trips;
using TerraMap.Samples.Avalonia.Services.Views.TripViews;
using TerraMap.Samples.Maui.Brokers.Locations;
using TerraMap.Samples.Maui.Brokers.Maps;
using TerraMap.Views.Services.Views.MapViews;

namespace TerraMap.Samples.Maui.Views.Pages
{
    public partial class TripPage : ContentPage
    {
        private readonly TripViewService tripViewService;

        public TripPage(
            MapBroker mapBroker,
            IMapViewService mapViewService,
            PhoneLocationBroker phoneLocationBroker,
            NavigationBroker navigationBroker)
        {
            InitializeComponent();
            IMapRenderer mapRenderer = mapBroker.CreateMapRenderer(Platform.CurrentActivity);
            this.tripViewService = new TripViewService(mapRenderer, phoneLocationBroker, navigationBroker);
            this.tripViewService.TripChanged += (_, trip) => ShowTrip(trip);
            ShowTrip(this.tripViewService.Trip);

            mapRenderer.MapTapped += (_, eventArgs) =>
                Dispatcher.Dispatch(() =>
                    Run(() => this.tripViewService.ChooseDestinationAsync(eventArgs.Coordinate)));

            StartOrStop.Clicked += (_, _) => Run(StartOrStopAsync);

            Map.InitialCamera = new MapCamera
            {
                Center = new Coordinate { Latitude = 6.5244, Longitude = 3.3792 },
                Zoom = 11
            };

            Map.Ready += (_, _) => Run(this.tripViewService.StartAsync);
            Map.Failed += (_, eventArgs) => ShowFailure(eventArgs.Exception);
            Map.MapViewService = mapViewService;
            Map.MapSourceId = mapBroker.MapSourceId;
            Map.Renderer = mapRenderer;
        }

        private async ValueTask StartOrStopAsync()
        {
            if (this.tripViewService.Trip.IsRunning)
            {
                this.tripViewService.Stop();
            }
            else
            {
                await this.tripViewService.DriveAsync(isSimulated: Simulate.IsToggled);
            }
        }

        private void ShowTrip(TripView trip)
        {
            Instruction.Text = trip.Title;
            Detail.Text = trip.Detail;
            StartOrStop.Text = trip.IsRunning ? "Stop" : "Start";
            StartOrStop.IsEnabled = trip.IsRunning || trip.IsStartPossible;
            Simulate.IsEnabled = trip.IsRunning is false;
            DeviceDisplay.Current.KeepScreenOn = trip.IsRunning;
        }

        private async void Run(Func<ValueTask> function)
        {
            try
            {
                await function();
            }
            catch (Exception exception)
            {
                ShowFailure(exception);
            }
        }

        private void ShowFailure(Exception exception) =>
            Detail.Text = (exception.InnerException ?? exception).Message;
    }
}
