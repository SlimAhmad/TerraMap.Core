// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Threading;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Rendering.Skia;
using TerraMap.Samples.Avalonia.Brokers.Locations;
using TerraMap.Samples.Avalonia.Brokers.Navigations;
using TerraMap.Samples.Avalonia.Brokers.Places;
using TerraMap.Samples.Avalonia.Models.Trips;
using TerraMap.Samples.Avalonia.Services.Views.TripViews;
using TerraMap.Views.Services.Views.MapViews;

namespace TerraMap.Samples.Avalonia.Views.Pages
{
    public partial class TripPage : UserControl, IAsyncDisposable
    {
        private readonly NavigationBroker navigationBroker;
        private readonly PlaceBroker placeBroker;
        private readonly bool isSimulationOnly;
        private readonly TripViewService tripViewService;

        public TripPage() =>
            InitializeComponent();

        /// <param name="mapSourceId">The tiles to show, or null if the map has its own.</param>
        /// <param name="isSimulationOnly">True on a device that doesn't know where it is.</param>
        public TripPage(
            IMapRenderer mapRenderer,
            IMapViewService mapViewService,
            string mapSourceId,
            ILocationBroker locationBroker,
            NavigationBroker navigationBroker,
            PlaceBroker placeBroker,
            bool isSimulationOnly)
            : this()
        {
            this.navigationBroker = navigationBroker;
            this.placeBroker = placeBroker;
            this.isSimulationOnly = isSimulationOnly;

            this.tripViewService =
                new TripViewService(mapRenderer, locationBroker, navigationBroker, placeBroker);

            this.tripViewService.TripChanged += (_, trip) => ShowTrip(trip);
            ShowTrip(this.tripViewService.Trip);
            Simulate.IsChecked = isSimulationOnly;
            DriveIn3D.IsVisible = this.tripViewService.Is3DSupported;
            Night.IsVisible = this.tripViewService.IsNightSupported;
            SetUpSearch();

            mapRenderer.MapTapped += (_, eventArgs) =>
                Dispatcher.UIThread.Post(() =>
                    Run(() => ChoosePlaceOnMapAsync(eventArgs.Coordinate)));

            StartOrStop.Click += (_, _) => Run(StartOrStopAsync);
            FollowAgain.Click += (_, _) => Run(this.tripViewService.FollowAgainAsync);

            Night.IsCheckedChanged += (_, _) =>
                Run(() => this.tripViewService.ShowNightAsync(Night.IsChecked is true));

            Map.InitialCamera = new MapCamera
            {
                Center = new Coordinate { Latitude = 6.5244, Longitude = 3.3792 },
                Zoom = 11
            };

            Map.Ready += (_, _) => Run(this.tripViewService.StartAsync);
            Map.Failed += (_, eventArgs) => ShowFailure(eventArgs.Exception);
            Map.MapViewService = mapViewService;
            Map.MapSourceId = mapSourceId;
            Map.Renderer = mapRenderer;
        }

        /// <summary>
        /// Occurs when a trip starts, goes on or ends.
        /// </summary>
        public event EventHandler<TripView> TripChanged;

        public async ValueTask DisposeAsync()
        {
            await this.tripViewService.DisposeAsync();
            await Map.Renderer.DisposeAsync();
            await this.navigationBroker.DisposeAsync();
            await this.placeBroker.DisposeAsync();
        }

        private async ValueTask StartOrStopAsync()
        {
            if (this.tripViewService.Trip.IsRunning)
            {
                this.tripViewService.Stop();
            }
            else
            {
                CloseSearch();
                await this.tripViewService.DriveAsync(
                    isSimulated: Simulate.IsChecked is true,
                    isIn3D: DriveIn3D.IsChecked is true);
            }
        }

        private void ShowTrip(TripView trip)
        {
            Instruction.Text = trip.Title;
            Heading.Text = trip.Title;
            Heading.IsVisible = trip.IsRunning is false;
            Detail.Text = trip.Detail;
            Banner.IsVisible = trip.IsRunning;
            SearchCard.IsVisible = trip.IsRunning is false;
            ShowPlaceNames(trip);
            StartOrStop.Content = trip.IsRunning ? "Stop" : "Start";
            StartOrStop.IsEnabled = trip.IsRunning || trip.IsStartPossible;

            Simulate.IsVisible = this.isSimulationOnly is false && trip.IsSimulationRequired is false;
            Choices.IsVisible = trip.IsRunning is false;
            FollowAgain.IsVisible = trip.IsRunning;
            FollowAgain.IsEnabled = trip.IsMapMoved;
            TripChanged?.Invoke(this, trip);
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
