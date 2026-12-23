// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using TerraMap.Abstractions.Geometries;
using TerraMap.Samples.Avalonia.Models.Trips;

namespace TerraMap.Samples.Maui.Views.Pages
{
    public partial class TripPage
    {
        private static readonly TripPlace yourLocation = null;
        private static readonly List<TripPlace> noPlaces = new List<TripPlace>();
        private static readonly TimeSpan typingDelay = TimeSpan.FromMilliseconds(300);
        private CancellationTokenSource searchCancellationTokenSource;
        private Entry activeSearchBox;

        private void SetUpSearch()
        {
            SourceCredit.Text = $"{this.tripViewService.SourceCredit} For trying out only: watch the road.";
            SearchCredit.Text = this.tripViewService.SearchCredit;
            SearchCredit.IsVisible = this.tripViewService.SearchCredit is not null;
            UseLocation.Clicked += (_, _) => Run(() => ChoosePlaceAsync(yourLocation));
            Search.Clicked += (_, _) => Run(SearchAsync);

            foreach (Entry searchBox in new[] { Start, Destination })
            {
                searchBox.Focused += (_, _) => OpenSearch(searchBox);
                searchBox.TextChanged += (_, _) => ShowSearchText(searchBox);
                searchBox.Completed += (_, _) => Run(SearchAsync);
            }
        }

        private void OpenSearch(Entry searchBox)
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

        private void ShowSearchText(Entry searchBox)
        {
            if (searchBox != this.activeSearchBox)
            {
                return;
            }

            this.searchCancellationTokenSource?.Cancel();
            BindableLayout.SetItemsSource(Results, noPlaces);
            SearchStatus.IsVisible = false;
            bool isTextEntered = string.IsNullOrWhiteSpace(searchBox.Text) is false;
            Search.IsVisible = isTextEntered && this.tripViewService.AreSuggestionsSupported is false;
            Search.Text = $"Search for \"{searchBox.Text}\"";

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

            await HideKeyboardAsync(this.activeSearchBox);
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
                BindableLayout.SetItemsSource(Results, tripPlaces);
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
            await HideKeyboardAsync(this.activeSearchBox);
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

        private static async ValueTask HideKeyboardAsync(Entry searchBox)
        {
            if (searchBox is null)
            {
                return;
            }

            await searchBox.HideSoftInputAsync(CancellationToken.None);
            searchBox.Unfocus();
        }

        private void OnPlaceTapped(object sender, TappedEventArgs eventArgs)
        {
            if ((sender as BindableObject)?.BindingContext is TripPlace tripPlace)
            {
                Run(() => ChoosePlaceAsync(tripPlace));
            }
        }
    }
}
