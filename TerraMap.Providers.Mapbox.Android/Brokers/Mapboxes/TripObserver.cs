// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using Com.Mapbox.Api.Directions.V5.Models;
using Com.Mapbox.Common.Location;
using Com.Mapbox.Navigation.Base.Route;
using Com.Mapbox.Navigation.Base.Trip.Model;
using Com.Mapbox.Navigation.Core;
using Com.Mapbox.Navigation.Core.Directions.Session;
using Com.Mapbox.Navigation.Core.Trip.Session;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using ITripLocationObserver = Com.Mapbox.Navigation.Core.Trip.Session.ILocationObserver;

namespace TerraMap.Providers.Mapbox.Android.Brokers.Mapboxes
{
    // Mapbox calls every method on the main thread.
    internal sealed class TripObserver :
        Java.Lang.Object,
        IRoutesObserver,
        ITripLocationObserver,
        IRouteProgressObserver,
        IVoiceInstructionsObserver
    {
        private readonly MapboxTripFeed mapboxTripFeed;
        private MapboxRoute mapboxRoute;
        private string navigationRouteId;
        private string voiceLanguage;
        private bool isRerouted;
        private MapboxLocation rawLocation;
        private MapboxLocation enhancedLocation;

        public TripObserver(MapboxTripFeed mapboxTripFeed) =>
            this.mapboxTripFeed = mapboxTripFeed;

        internal void Register(MapboxNavigation mapboxNavigation)
        {
            mapboxNavigation.RegisterRoutesObserver(this);
            mapboxNavigation.RegisterLocationObserver(this);
            mapboxNavigation.RegisterRouteProgressObserver(this);
            mapboxNavigation.RegisterVoiceInstructionsObserver(this);
        }

        internal void Unregister(MapboxNavigation mapboxNavigation)
        {
            mapboxNavigation.UnregisterVoiceInstructionsObserver(this);
            mapboxNavigation.UnregisterRouteProgressObserver(this);
            mapboxNavigation.UnregisterLocationObserver(this);
            mapboxNavigation.UnregisterRoutesObserver(this);
        }

        // Mapbox also reports traffic updates of the same route, which keeps its id.
        public void OnRoutesChanged(RoutesUpdatedResult result)
        {
            if (result.NavigationRoutes.FirstOrDefault() is { } navigationRoute
                && navigationRoute.Id != this.navigationRouteId)
            {
                this.isRerouted = this.navigationRouteId is not null;
                SetRoute(navigationRoute);
            }
        }

        public void OnNewRawLocation(LocationCls rawLocation) =>
            this.rawLocation = MapboxLocationMappings.MapToMapboxLocation(rawLocation);

        public void OnNewLocationMatcherResult(LocationMatcherResult locationMatcherResult) =>
            this.enhancedLocation =
                MapboxLocationMappings.MapToMapboxLocation(locationMatcherResult.EnhancedLocation);

        public void OnRouteProgressChanged(RouteProgress routeProgress)
        {
            RouteLegProgress routeLegProgress = routeProgress.CurrentLegProgress;
            RouteStepProgress routeStepProgress = routeLegProgress?.CurrentStepProgress;

            bool isReportable = this.enhancedLocation is not null
                && routeStepProgress is not null
                && routeProgress.NavigationRoute.Id == this.navigationRouteId;

            if (isReportable)
            {
                this.mapboxTripFeed.AddProgress(new MapboxTripProgress
                {
                    State = MapToMapboxTripState(routeProgress.CurrentState),
                    IsRerouted = this.isRerouted,
                    Route = this.mapboxRoute,
                    LegIndex = routeLegProgress.LegIndex,
                    StepIndex = routeStepProgress.StepIndex,
                    StepDistanceRemaining = routeStepProgress.DistanceRemaining,
                    DistanceRemaining = routeProgress.DistanceRemaining,
                    DurationRemaining = routeProgress.DurationRemaining,
                    RawLocation = this.rawLocation ?? this.enhancedLocation,
                    EnhancedLocation = this.enhancedLocation
                });

                this.isRerouted = false;
            }
        }

        public void OnNewVoiceInstructions(VoiceInstructions voiceInstructions) =>
            this.mapboxTripFeed.AddVoiceAnnouncement(voiceInstructions.Announcement(), this.voiceLanguage);

        private void SetRoute(NavigationRoute navigationRoute)
        {
            DirectionsRoute directionsRoute = navigationRoute.DirectionsRoute;
            this.mapboxRoute = MapboxRouteReader.ReadRoute(directionsRoute.ToJson());
            this.voiceLanguage = directionsRoute.VoiceLanguage();
            this.navigationRouteId = navigationRoute.Id;
        }

        private static MapboxTripState MapToMapboxTripState(RouteProgressState routeProgressState)
        {
            return routeProgressState.Name() switch
            {
                "TRACKING" => MapboxTripState.Tracking,
                "COMPLETE" => MapboxTripState.Complete,
                "OFF_ROUTE" => MapboxTripState.OffRoute,
                "UNCERTAIN" => MapboxTripState.Uncertain,
                _ => MapboxTripState.Initialized
            };
        }
    }
}
