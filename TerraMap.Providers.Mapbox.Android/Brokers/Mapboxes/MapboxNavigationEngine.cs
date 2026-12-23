// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Android.Content;
using Com.Mapbox.Api.Directions.V5.Models;
using Com.Mapbox.Navigation.Base.Options;
using Com.Mapbox.Navigation.Base.Route;
using Com.Mapbox.Navigation.Core;
using Com.Mapbox.Navigation.Core.Mapmatching;
using TerraMap.Providers.Mapbox.Android.Models.Configurations;
using NavigationEngineProvider = Com.Mapbox.Navigation.Core.MapboxNavigationProvider;

namespace TerraMap.Providers.Mapbox.Android.Brokers.Mapboxes
{
    // Mapbox allows one navigation engine in a process. This starts it when it is first needed, and uses
    // the app's own if there is one.
    internal sealed class MapboxNavigationEngine : IDisposable
    {
        private readonly MapboxAndroidConfiguration mapboxAndroidConfiguration;
        private readonly Context context;
        private bool isOwned;
        private bool isDisposed;

        public MapboxNavigationEngine(
            MapboxAndroidConfiguration mapboxAndroidConfiguration,
            Context context)
        {
            this.mapboxAndroidConfiguration = mapboxAndroidConfiguration;
            this.context = context;
        }

        internal Context Context => this.context;

        // Call it on the main thread.
        internal MapboxNavigation GetMapboxNavigation()
        {
            ObjectDisposedException.ThrowIf(this.isDisposed, this);

            if (NavigationEngineProvider.IsCreated)
            {
                return NavigationEngineProvider.Retrieve();
            }

            this.isOwned = true;

            return NavigationEngineProvider.Create(CreateNavigationOptions());
        }

        internal ValueTask<MapboxRoutesAnswer> RequestRoutesAsync(
            RouteOptions routeOptions,
            TimeSpan timeout,
            CancellationToken cancellationToken)
        {
            var routesCallback = new RoutesCallback();

            return MapboxCall.RunAsync(
                routesCallback.Answer,
                start: () =>
                {
                    MapboxNavigation mapboxNavigation = GetMapboxNavigation();
                    long requestId = mapboxNavigation.RequestRoutes(routeOptions, routesCallback);

                    return () => mapboxNavigation.CancelRouteRequest(requestId);
                },
                timeout,
                cancellationToken);
        }

        internal ValueTask<IList<MapMatchingMatch>> RequestMapMatchingAsync(
            MapMatchingOptions mapMatchingOptions,
            TimeSpan timeout,
            CancellationToken cancellationToken)
        {
            var mapMatchingCallback = new MapMatchingCallback();

            return MapboxCall.RunAsync(
                mapMatchingCallback.Answer,
                start: () =>
                {
                    MapboxNavigation mapboxNavigation = GetMapboxNavigation();
                    long requestId = mapboxNavigation.RequestMapMatching(mapMatchingOptions, mapMatchingCallback);

                    return () => mapboxNavigation.CancelMapMatchingRequest(requestId);
                },
                timeout,
                cancellationToken);
        }

        public void Dispose()
        {
            MainThread.Post(() =>
            {
                if (this.isOwned && this.isDisposed is false && NavigationEngineProvider.IsCreated)
                {
                    NavigationEngineProvider.Destroy();
                }

                this.isDisposed = true;
            });
        }

        private NavigationOptions CreateNavigationOptions()
        {
            var builder = new NavigationOptions.Builder(this.context);

            if (this.mapboxAndroidConfiguration.LocationProvider is not null)
            {
                builder.LocationOptions(new LocationOptions.Builder()
                    .LocationProviderFactory(
                        new LocationFeedFactory(this.mapboxAndroidConfiguration),
                        LocationOptions.LocationProviderType.Mixed)
                    .Build());
            }

            return builder.Build();
        }
    }
}
