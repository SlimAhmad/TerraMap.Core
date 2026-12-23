// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Abstractions.Routes;
using TerraMap.Samples.Avalonia.Models.Trips;

namespace TerraMap.Samples.Avalonia.Services.Views.TripViews
{
    public sealed partial class TripViewService
    {
        private readonly Dictionary<string, List<TripPlace>> foundPlaces =
            new Dictionary<string, List<TripPlace>>(StringComparer.OrdinalIgnoreCase);

        private CancellationTokenSource previewCancellationTokenSource;
        private TripPlace start;
        private TripPlace destination;

        private Coordinate StartCoordinate =>
            this.start?.Coordinate ?? this.deviceLocation?.Coordinate;

        /// <summary>
        /// Gets whether the page may search while the user types.
        /// </summary>
        public bool AreSuggestionsSupported => this.placeBroker.AreSuggestionsSupported;

        /// <summary>
        /// Gets the credit to show with the found places, or null if there is none.
        /// </summary>
        public string SearchCredit => this.placeBroker.Credit;

        /// <summary>
        /// Gets where the routes and the places come from.
        /// </summary>
        public string SourceCredit => SearchCredit is null
            ? "Routes: OSRM. Search: Nominatim. © OpenStreetMap contributors."
            : $"Routes and search: {SearchCredit}.";

        /// <summary>
        /// Finds places by name or address, the ones near the start first. Nominatim's policy asks apps
        /// not to repeat a search, so its results are kept while the page is open. Mapbox's terms forbid
        /// keeping suggestions.
        /// </summary>
        public async ValueTask<List<TripPlace>> FindPlacesAsync(
            string text,
            CancellationToken cancellationToken)
        {
            string query = text.Trim();

            if (AreSuggestionsSupported)
            {
                List<PlaceSuggestion> placeSuggestions =
                    await this.placeBroker.GetPlaceSuggestionsAsync(
                        query,
                        center: StartCoordinate,
                        cancellationToken);

                return placeSuggestions.Select(CreateTripPlace).ToList();
            }

            if (this.foundPlaces.TryGetValue(query, out List<TripPlace> knownPlaces))
            {
                return knownPlaces;
            }

            List<Place> places =
                await this.placeBroker.GetPlacesAsync(query, center: StartCoordinate, cancellationToken);

            List<TripPlace> tripPlaces = places.Select(CreateTripPlace).ToList();
            this.foundPlaces[query] = tripPlaces;

            return tripPlaces;
        }

        /// <param name="tripPlace">Where the trip starts, or null for where the device is.</param>
        public async ValueTask ChooseStartAsync(TripPlace tripPlace)
        {
            if (Trip.IsRunning is false)
            {
                this.start = await LocateAsync(tripPlace);
                await PreviewTripAsync();
            }
        }

        public async ValueTask ChooseDestinationAsync(TripPlace tripPlace)
        {
            if (Trip.IsRunning is false)
            {
                this.destination = await LocateAsync(tripPlace);
                await PreviewTripAsync();
            }
        }

        // A suggestion has a name only. Mapbox tells where the place is once the user picks it.
        private async ValueTask<TripPlace> LocateAsync(TripPlace tripPlace)
        {
            if (tripPlace?.Suggestion is null)
            {
                return tripPlace;
            }

            Place place =
                await this.placeBroker.GetPlaceAsync(tripPlace.Suggestion, CancellationToken.None);

            return new TripPlace
            {
                Name = tripPlace.Name,
                Detail = tripPlace.Detail,
                Coordinate = place.Coordinate
            };
        }

        private async ValueTask PreviewTripAsync()
        {
            this.previewCancellationTokenSource?.Cancel();
            using var cancellationTokenSource = new CancellationTokenSource();
            this.previewCancellationTokenSource = cancellationTokenSource;

            try
            {
                await ShowPlacesAsync();

                if (this.destination is null || StartCoordinate is null)
                {
                    await AskForPlacesAsync();
                }
                else
                {
                    await PreviewRouteAsync(cancellationTokenSource.Token);
                }
            }
            catch (OperationCanceledException) when (cancellationTokenSource.IsCancellationRequested)
            { }
            catch (Exception exception)
            {
                ShowTrip(TripStage.ReadyToStart, title: "The route isn't known yet", DescribeFailure(exception));
            }
            finally
            {
                if (this.previewCancellationTokenSource == cancellationTokenSource)
                {
                    this.previewCancellationTokenSource = null;
                }
            }
        }

        private async ValueTask ShowPlacesAsync()
        {
            this.isSimulatedArrivalShown = false;
            await ShowRouteAsync(noRoute);
            await ShowStartAsync(this.start?.Coordinate);
            await ShowDestinationAsync(this.destination?.Coordinate);

            if (this.deviceLocation is not null)
            {
                await RemoveCarAsync();
                await ShowCarAsync(this.deviceLocation.Coordinate);
            }
        }

        private async ValueTask AskForPlacesAsync()
        {
            if (StartCoordinate is null)
            {
                ShowTrip(
                    TripStage.ChoosingDestination,
                    title: "Looking for your location",
                    detail: "You can also search for a start.");

                return;
            }

            ShowTrip(
                TripStage.ChoosingDestination,
                title: "Where do you want to go?",
                detail: "Search for a place, or tap the map.");

            await ShowCameraAsync(StartCoordinate, ChoosingZoom);
        }

        private async ValueTask PreviewRouteAsync(CancellationToken cancellationToken)
        {
            ShowTrip(TripStage.ChoosingDestination, title: "Finding the route", detail: string.Empty);

            Route route = await this.navigationBroker.GetFastestRouteAsync(
                StartCoordinate,
                this.destination.Coordinate,
                cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            ShowTrip(
                TripStage.ReadyToStart,
                title: $"{DescribeDuration(route.Duration)}, {DescribeDistance(route.DistanceInMeters)}",
                detail: this.start is null
                    ? "Press Start when you are ready."
                    : "This trip doesn't start where you are, so Start shows the drive on the screen.");

            await ShowRouteAsync(route.Path.Coordinates);
            await ShowWholePathAsync(route.Path.Coordinates, maximumZoom: ChoosingZoom);
        }

        private static TripPlace CreateTripPlace(PlaceSuggestion placeSuggestion)
        {
            return new TripPlace
            {
                Name = placeSuggestion.Name,
                Detail = placeSuggestion.Description,
                Suggestion = placeSuggestion
            };
        }

        private static TripPlace CreateTripPlace(Place place)
        {
            string address = place.Address?.Text ?? string.Empty;
            string name = string.IsNullOrWhiteSpace(place.Name) ? address.Split(',')[0] : place.Name;

            return new TripPlace
            {
                Name = name,
                Detail = address.StartsWith(name, StringComparison.Ordinal)
                    ? address[name.Length..].TrimStart(',', ' ')
                    : address,
                Coordinate = place.Coordinate
            };
        }
    }
}
