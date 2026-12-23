// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Com.Mapbox.Api.Directions.V5.Models;
using Com.Mapbox.Navigation.Base.Route;
using Com.Mapbox.Navigation.Core.Mapmatching;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Android.Brokers.Mapboxes
{
    internal sealed partial class AndroidMapboxBroker
    {
        public async ValueTask<MapboxMatchResponse> GetMatchResponseAsync(
            RouteProfile routeProfile,
            string coordinates,
            string timestamps,
            string radiuses,
            CancellationToken cancellationToken = default)
        {
            MapMatchingOptions mapMatchingOptions = CreateMapMatchingOptions(
                GetProfileName(routeProfile, this.drivingProfileName),
                coordinates,
                timestamps,
                radiuses);

            IList<MapMatchingMatch> mapMatchingMatches =
                await this.mapboxNavigationEngine.RequestMapMatchingAsync(
                    mapMatchingOptions,
                    this.timeout,
                    cancellationToken);

            return new MapboxMatchResponse
            {
                Code = SuccessCode,
                Matchings = mapMatchingMatches.Select(MapToMapboxMatching).ToList(),

                Tracepoints = MapboxTracepointAligner.AlignTracepoints(
                    coordinates,
                    matchedTracepoints: mapMatchingMatches.SelectMany(MapToMapboxTracepoints).ToList())
            };
        }

        private static MapMatchingOptions CreateMapMatchingOptions(
            string profileName,
            string coordinates,
            string timestamps,
            string radiuses)
        {
            var builder = new MapMatchingOptions.Builder();
            builder.Profile(profileName);
            builder.Coordinates(coordinates);

            if (timestamps is not null)
            {
                builder.Timestamps(timestamps.Split(';').Select(timestamp =>
                    Java.Lang.Integer.ValueOf(int.Parse(timestamp, CultureInfo.InvariantCulture))).ToList());
            }

            if (radiuses is not null)
            {
                builder.Radiuses(radiuses.Split(';').Select(radius =>
                    Java.Lang.Double.ValueOf(double.Parse(radius, CultureInfo.InvariantCulture))).ToList());
            }

            return builder.Build();
        }

        private static MapboxMatching MapToMapboxMatching(MapMatchingMatch mapMatchingMatch)
        {
            MapboxRoute mapboxRoute =
                MapboxRouteReader.ReadRoute(mapMatchingMatch.NavigationRoute.DirectionsRoute.ToJson());

            return new MapboxMatching
            {
                Confidence = mapMatchingMatch.Confidence,
                Distance = mapboxRoute.Distance,
                Duration = mapboxRoute.Duration,
                Geometry = mapboxRoute.Geometry
            };
        }

        private static IEnumerable<MapboxTracepoint> MapToMapboxTracepoints(
            MapMatchingMatch mapMatchingMatch,
            int matchingIndex)
        {
            IList<DirectionsWaypoint> directionsWaypoints = mapMatchingMatch.NavigationRoute.Waypoints ?? [];

            return directionsWaypoints.Select(directionsWaypoint => new MapboxTracepoint
            {
                MatchingsIndex = matchingIndex,

                Location =
                [
                    directionsWaypoint.Location().Longitude(),
                    directionsWaypoint.Location().Latitude()
                ],

                Name = directionsWaypoint.Name()
            });
        }
    }
}
