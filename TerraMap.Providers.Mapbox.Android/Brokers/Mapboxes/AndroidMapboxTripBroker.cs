// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Android;
using Android.Content.PM;
using Android.Runtime;
using Com.Mapbox.Bindgen;
using Com.Mapbox.Common.Location;
using Com.Mapbox.Navigation.Base.Route;
using Com.Mapbox.Navigation.Core;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Providers.Mapbox.Android.Models.Configurations;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Android.Brokers.Mapboxes
{
    internal sealed class AndroidMapboxTripBroker : IMapboxTripBroker
    {
        private readonly MapboxAndroidConfiguration mapboxAndroidConfiguration;
        private readonly MapboxNavigationEngine mapboxNavigationEngine;
        private readonly string drivingProfileName;
        private readonly SemaphoreSlim tripSemaphore = new SemaphoreSlim(initialCount: 1, maxCount: 1);
        private volatile RunningTrip runningTrip;

        public AndroidMapboxTripBroker(
            MapboxAndroidConfiguration mapboxAndroidConfiguration,
            MapboxNavigationEngine mapboxNavigationEngine)
        {
            this.mapboxAndroidConfiguration = mapboxAndroidConfiguration;
            this.mapboxNavigationEngine = mapboxNavigationEngine;
            this.drivingProfileName = AndroidMapboxBroker.GetDrivingProfileName(mapboxAndroidConfiguration);
        }

        public async ValueTask<MapboxTrip> StartTripAsync(
            MapboxTrip mapboxTrip,
            CancellationToken cancellationToken = default)
        {
            if (IsLocationForbidden())
            {
                return CreateRejectedTrip(
                    mapboxTrip,
                    code: "LocationForbidden",
                    message: "Let the app use the phone's location first.");
            }

            LocationCls location = await GetCurrentLocationAsync(cancellationToken);

            MapboxRoutesAnswer mapboxRoutesAnswer = await this.mapboxNavigationEngine.RequestRoutesAsync(
                MapboxRouteOptions.Create(
                    AndroidMapboxBroker.GetProfileName(mapboxTrip.Request.Profile, this.drivingProfileName),
                    CreateCoordinates(location, mapboxTrip.Coordinates),
                    isAlternativesIncluded: false,
                    mapboxTrip.Request.Language,
                    mapboxTrip.Request.Vehicle),
                this.mapboxAndroidConfiguration.Timeout,
                cancellationToken);

            if (mapboxRoutesAnswer.NavigationRoutes is null)
            {
                return CreateRejectedTrip(mapboxTrip, mapboxRoutesAnswer.Code, mapboxRoutesAnswer.Message);
            }

            await this.tripSemaphore.WaitAsync(cancellationToken);

            try
            {
                await StopRunningTripAsync();

                return await StartTripAsync(mapboxTrip, mapboxRoutesAnswer, cancellationToken);
            }
            finally
            {
                this.tripSemaphore.Release();
            }
        }

        public async ValueTask<MapboxTripProgress> GetTripProgressByIdAsync(
            Guid mapboxTripId,
            CancellationToken cancellationToken = default)
        {
            RunningTrip trip = this.runningTrip;

            return trip?.MapboxTrip.Id == mapboxTripId
                ? await trip.MapboxTripFeed.ReadProgressAsync(cancellationToken)
                : null;
        }

        public async ValueTask<MapboxTrip> StopTripByIdAsync(
            Guid mapboxTripId,
            CancellationToken cancellationToken = default)
        {
            await this.tripSemaphore.WaitAsync(cancellationToken);

            try
            {
                return this.runningTrip?.MapboxTrip.Id == mapboxTripId ? await StopRunningTripAsync() : null;
            }
            finally
            {
                this.tripSemaphore.Release();
            }
        }

        private async ValueTask<MapboxTrip> StartTripAsync(
            MapboxTrip mapboxTrip,
            MapboxRoutesAnswer mapboxRoutesAnswer,
            CancellationToken cancellationToken)
        {
            var mapboxTripFeed = new MapboxTripFeed();
            var tripObserver = new TripObserver(mapboxTripFeed);

            var startedTrip = new MapboxTrip
            {
                Id = Guid.NewGuid(),
                Request = mapboxTrip.Request,
                Coordinates = mapboxTrip.Coordinates,
                StartedDate = DateTimeOffset.UtcNow,

                RouteResponse = new MapboxRouteResponse
                {
                    Code = mapboxRoutesAnswer.Code,

                    Routes = mapboxRoutesAnswer.NavigationRoutes.Select(navigationRoute =>
                        MapboxRouteReader.ReadRoute(navigationRoute.DirectionsRoute.ToJson())).ToList()
                }
            };

            this.runningTrip = new RunningTrip(startedTrip, mapboxTripFeed, tripObserver);

            try
            {
                await ForgetLastLocationAsync(cancellationToken);

                await SetNavigationRoutesAsync(
                    tripObserver,
                    mapboxRoutesAnswer.NavigationRoutes,
                    cancellationToken);
            }
            catch
            {
                await StopRunningTripAsync();

                throw;
            }

            return startedTrip;
        }

        // Mapbox still knows where the last trip ended. If the new one starts elsewhere, Mapbox takes the
        // old location for a wrong turn, and plans another route at once.
        private async ValueTask ForgetLastLocationAsync(CancellationToken cancellationToken)
        {
            var tripSessionResetCallback = new TripSessionResetCallback();

            await MapboxCall.RunAsync(
                tripSessionResetCallback.Answer,
                start: () =>
                {
                    this.mapboxNavigationEngine.GetMapboxNavigation().ResetTripSession(tripSessionResetCallback);

                    return () => { };
                },
                this.mapboxAndroidConfiguration.Timeout,
                cancellationToken);
        }

        private async ValueTask SetNavigationRoutesAsync(
            TripObserver tripObserver,
            IList<NavigationRoute> navigationRoutes,
            CancellationToken cancellationToken)
        {
            var routesSetCallback = new RoutesSetCallback();

            await MapboxCall.RunAsync(
                routesSetCallback.Answer,
                start: () =>
                {
                    MapboxNavigation mapboxNavigation = this.mapboxNavigationEngine.GetMapboxNavigation();
                    tripObserver.Register(mapboxNavigation);
                    mapboxNavigation.SetNavigationRoutes(navigationRoutes, initialLegIndex: 0, routesSetCallback);

                    mapboxNavigation.StartTripSession(
                        this.mapboxAndroidConfiguration.IsBackgroundNavigationAllowed);

                    return () => { };
                },
                this.mapboxAndroidConfiguration.Timeout,
                cancellationToken);
        }

        private async ValueTask<MapboxTrip> StopRunningTripAsync()
        {
            RunningTrip trip = this.runningTrip;

            if (trip is null)
            {
                return null;
            }

            this.runningTrip = null;
            trip.MapboxTripFeed.End();

            await MainThread.RunAsync(() =>
            {
                MapboxNavigation mapboxNavigation = this.mapboxNavigationEngine.GetMapboxNavigation();
                trip.TripObserver.Unregister(mapboxNavigation);
                mapboxNavigation.SetNavigationRoutes([], initialLegIndex: 0);
                mapboxNavigation.StopTripSession();

                return true;
            });

            return trip.MapboxTrip;
        }

        private async ValueTask<LocationCls> GetCurrentLocationAsync(CancellationToken cancellationToken)
        {
            var firstLocationObserver = new FirstLocationObserver();
            IDeviceLocationProvider deviceLocationProvider = GetDeviceLocationProvider();

            try
            {
                return await MapboxCall.RunAsync(
                    firstLocationObserver.Answer,
                    start: () =>
                    {
                        deviceLocationProvider.AddLocationObserver(firstLocationObserver);

                        return deviceLocationProvider.GetLastLocation(firstLocationObserver).Cancel;
                    },
                    this.mapboxAndroidConfiguration.Timeout,
                    cancellationToken);
            }
            finally
            {
                MainThread.Post(() => deviceLocationProvider.RemoveLocationObserver(firstLocationObserver));
            }
        }

        private IDeviceLocationProvider GetDeviceLocationProvider()
        {
            if (this.mapboxAndroidConfiguration.LocationProvider is not null)
            {
                return new LocationFeed(this.mapboxAndroidConfiguration);
            }

            Expected expected =
                LocationServiceFactory.OrCreate.GetDeviceLocationProvider((LocationProviderRequest)null);

            return expected.IsValue
                ? expected.Value.JavaCast<IDeviceLocationProvider>()
                : throw new InvalidOperationException(expected.Error.JavaCast<LocationError>().Message);
        }

        private bool IsLocationForbidden()
        {
            return this.mapboxAndroidConfiguration.LocationProvider is null
                && IsForbidden(Manifest.Permission.AccessFineLocation)
                && IsForbidden(Manifest.Permission.AccessCoarseLocation);
        }

        private bool IsForbidden(string permission) =>
            this.mapboxNavigationEngine.Context.CheckSelfPermission(permission) is not Permission.Granted;

        private static string CreateCoordinates(LocationCls location, string coordinates)
        {
            return string.Create(
                CultureInfo.InvariantCulture,
                $"{location.Longitude:0.#######},{location.Latitude:0.#######};{coordinates}");
        }

        private static MapboxTrip CreateRejectedTrip(MapboxTrip mapboxTrip, string code, string message)
        {
            return new MapboxTrip
            {
                Request = mapboxTrip.Request,
                Coordinates = mapboxTrip.Coordinates,
                RouteResponse = new MapboxRouteResponse { Code = code, Message = message }
            };
        }

        private sealed record RunningTrip(
            MapboxTrip MapboxTrip,
            MapboxTripFeed MapboxTripFeed,
            TripObserver TripObserver);
    }
}
