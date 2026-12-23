// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using TerraMap.Abstractions.Geometries;
using TerraMap.Samples.Avalonia.Models.Trips;

namespace TerraMap.Samples.Avalonia.Views.Pages
{
    public partial class TripPage
    {
        private static readonly TripPlace yourLocation = null;
        private static readonly List<TripPlace> noPlaces = new List<TripPlace>();
        private static readonly TimeSpan typingDelay = TimeSpan.FromMilliseconds(300);
        private CancellationTokenSource searchCancellationTokenSource;
        private TextBox activeSearchBox;

        private void SetUpSearch()
        {
            SourceCredit.Text = $"{this.tripViewService.SourceCredit} For trying out only: watch the road.";
            SearchCredit.Text = this.tripViewService.SearchCredit;
            SearchCredit.IsVisible = this.tripViewService.SearchCredit is not null;
            UseLocation.Click += (_, _) => Run(() => ChoosePlaceAsync(yourLocation));
            Search.Click += (_, _) => Run(SearchAsync);

            foreach (TextBox searchBox in new[] { Start, Destination })
            {
                searchBox.GotFocus += (_, _) => OpenSearch(searchBox);
                searchBox.TextChanged += (_, _) => ShowSearchText(searchBox);
                searchBox.KeyDown += OnSearchBoxKeyDown;
            }

            KeyDown += OnKeyDown;
        }

        private void OpenSearch(TextBox searchBox)
        {
            if (searchBox == this.activeSearchBox)
            {
                return;
            }

            this.activeSearchBox = null;
            ShowPlaceNames(this.tripViewService.Trip);
            this.activeSearchBox = searchBox;
            searchBox.Text = string.Empty;
            UseLocation.IsVisible = searchBox == Start;
            SearchPanel.IsVisible = true;
            ShowSearchText(searchBox);
        }

        private void ShowSearchText(TextBox searchBox)
        {
            if (searchBox != this.activeSearchBox)
            {
                return;
            }

            this.searchCancellationTokenSource?.Cancel();
            Results.ItemsSource = noPlaces;
            SearchStatus.IsVisible = false;
            bool isTextEntered = string.IsNullOrWhiteSpace(searchBox.Text) is false;
            Search.IsVisible = isTextEntered && this.tripViewService.AreSuggestionsSupported is false;
            Search.Content = $"Search for \"{searchBox.Text}\"";

            if (isTextEntered && this.tripViewService.AreSuggestionsSupported)
            {
                Run(() => FindPlacesAsync(searchBox.Text, typingDelay));
            }
        }

        private async ValueTask SearchAsync()
        {
            string text = this.activeSearchBox?.Text;

            if (string.IsNullOrWhiteSpace(text))
            {
                return;
            }

            Focus();
            await FindPlacesAsync(text, delay: TimeSpan.Zero);
        }

        // Mapbox suggests places while the user types. Nominatim's policy doesn't allow that.
        private async ValueTask FindPlacesAsync(string text, TimeSpan delay)
        {
            this.searchCancellationTokenSource?.Cancel();
            using var cancellationTokenSource = new CancellationTokenSource();
            this.searchCancellationTokenSource = cancellationTokenSource;
            Search.IsVisible = false;

            try
            {
                await Task.Delay(delay, cancellationTokenSource.Token);
                ShowSearchStatus("Searching");

                List<TripPlace> tripPlaces =
                    await this.tripViewService.FindPlacesAsync(text, cancellationTokenSource.Token);

                cancellationTokenSource.Token.ThrowIfCancellationRequested();
                Results.ItemsSource = tripPlaces;
                SearchStatus.IsVisible = false;

                if (tripPlaces.Count is 0)
                {
                    ShowSearchStatus($"Nothing found for \"{text}\". Try another name, or tap the map.");
                }
            }
            catch (OperationCanceledException) when (cancellationTokenSource.IsCancellationRequested)
            { }
            catch (Exception exception)
            {
                Search.IsVisible = true;
                ShowSearchStatus((exception.InnerException ?? exception).Message);
            }
            finally
            {
                if (this.searchCancellationTokenSource == cancellationTokenSource)
                {
                    this.searchCancellationTokenSource = null;
                }
            }
        }

        private async ValueTask ChoosePlaceOnMapAsync(Coordinate coordinate) =>
            await ChoosePlaceAsync(new TripPlace { Name = "Place on the map", Coordinate = coordinate });

        private async ValueTask ChoosePlaceAsync(TripPlace tripPlace)
        {
            bool isStart = this.activeSearchBox == Start;
            CloseSearch();

            if (isStart)
            {
                await this.tripViewService.ChooseStartAsync(tripPlace);
            }
            else
            {
                await this.tripViewService.ChooseDestinationAsync(tripPlace);
            }
        }

        private void CloseSearch()
        {
            this.searchCancellationTokenSource?.Cancel();
            this.activeSearchBox = null;
            SearchPanel.IsVisible = false;
            Focus();
            ShowPlaceNames(this.tripViewService.Trip);
        }

        private void ShowPlaceNames(TripView trip)
        {
            if (this.activeSearchBox is null)
            {
                Start.Text = trip.StartName;
                Destination.Text = trip.DestinationName;
            }
        }

        private void ShowSearchStatus(string text)
        {
            SearchStatus.Text = text;
            SearchStatus.IsVisible = true;
        }

        private void OnPlaceClicked(object sender, RoutedEventArgs eventArgs)
        {
            if ((sender as Control)?.DataContext is TripPlace tripPlace)
            {
                Run(() => ChoosePlaceAsync(tripPlace));
            }
        }

        private void OnSearchBoxKeyDown(object sender, KeyEventArgs eventArgs)
        {
            if (eventArgs.Key is Key.Enter)
            {
                eventArgs.Handled = true;
                Run(SearchAsync);
            }
        }

        private void OnKeyDown(object sender, KeyEventArgs eventArgs)
        {
            if (eventArgs.Key is Key.Escape)
            {
                CloseSearch();
            }
        }
    }
}
