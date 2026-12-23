// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Android.App;
using Android.OS;
using Com.Mapbox.Common;
using Com.Mapbox.Common.Location;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.Locations.Exceptions;
using TerraMap.Providers.Mapbox.Android.Models.Configurations;
using TerraMapLocationProvider = TerraMap.Abstractions.Locations.ILocationProvider;

namespace TerraMap.Providers.Mapbox.Android.Brokers.Mapboxes
{
    // Gives Mapbox's SDK the locations of a TerraMap provider in place of the phone's own.
    internal sealed class LocationFeed : Java.Lang.Object, IDeviceLocationProvider
    {
        private static readonly TimeSpan retryDelay = TimeSpan.FromSeconds(1);
        private static readonly TimeSpan maximumAge = TimeSpan.FromSeconds(10);
        private readonly MapboxAndroidConfiguration mapboxAndroidConfiguration;
        private readonly TerraMapLocationProvider locationProvider;
        private readonly Dictionary<ILocationObserver, CancellationTokenSource> observers;
        private readonly Lock observersLock = new Lock();

        public LocationFeed(MapboxAndroidConfiguration mapboxAndroidConfiguration)
        {
            this.mapboxAndroidConfiguration = mapboxAndroidConfiguration;
            this.locationProvider = mapboxAndroidConfiguration.LocationProvider;
            this.observers = [];
        }

        public string Name => this.locationProvider.Name;

        public void AddLocationObserver(ILocationObserver observer) =>
            AddLocationObserver(observer, Looper.MainLooper);

        public void AddLocationObserver(ILocationObserver observer, Looper looper)
        {
            var cancellationTokenSource = new CancellationTokenSource();

            lock (this.observersLock)
            {
                if (this.observers.TryAdd(observer, cancellationTokenSource) is false)
                {
                    return;
                }
            }

            _ = Task.Run(() => SendLocationsAsync(
                observer,
                new Handler(looper),
                cancellationTokenSource.Token));
        }

        public void RemoveLocationObserver(ILocationObserver observer)
        {
            lock (this.observersLock)
            {
                if (this.observers.Remove(observer, out CancellationTokenSource cancellationTokenSource))
                {
                    cancellationTokenSource.Cancel();
                }
            }
        }

        public ICancelable GetLastLocation(IGetLocationCallback callback)
        {
            var cancellationTokenSource = new CancellationTokenSource();

            _ = Task.Run(() => SendLastLocationAsync(callback, cancellationTokenSource.Token));

            return new CancelableSource(cancellationTokenSource);
        }

        // An intent carries locations to another process, which a provider inside the app doesn't need.
        public void RequestLocationUpdates(PendingIntent pendingIntent)
        { }

        public void RemoveLocationUpdates(PendingIntent pendingIntent)
        { }

        private async Task SendLocationsAsync(
            ILocationObserver observer,
            Handler handler,
            CancellationToken cancellationToken)
        {
            DateTimeOffset newestDate = DateTimeOffset.MinValue;

            while (cancellationToken.IsCancellationRequested is false)
            {
                try
                {
                    Location location = await this.locationProvider.GetLocationAsync(
                        new LocationRequest { RecordedAfter = newestDate },
                        cancellationToken);

                    if (location is null)
                    {
                        await Task.Delay(retryDelay, cancellationToken);
                        continue;
                    }

                    bool isOutdated = newestDate == DateTimeOffset.MinValue && IsOld(location);
                    newestDate = location.RecordedAt;

                    if (isOutdated)
                    {
                        continue;
                    }

                    IList<LocationCls> mapboxLocations = [MapToLocation(location)];
                    handler.Post(() => observer.OnLocationUpdateReceived(mapboxLocations));
                }
                catch (System.OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    return;
                }
                catch (Exception exception) when (IsProviderException(exception))
                {
                    // The provider logs its own failures, and the next location may come through.
                    await Task.Delay(retryDelay, CancellationToken.None);
                }
            }
        }

        private async Task SendLastLocationAsync(
            IGetLocationCallback callback,
            CancellationToken cancellationToken)
        {
            Location location = null;

            try
            {
                location = await this.locationProvider.GetLocationAsync(
                    new LocationRequest(),
                    cancellationToken);
            }
            catch (System.OperationCanceledException)
            {
                return;
            }
            catch (Exception exception) when (IsProviderException(exception))
            { }

            LocationCls mapboxLocation =
                location is null ? null : MapToLocation(location);

            MainThread.Post(() => callback.Run(mapboxLocation));
        }

        private LocationCls MapToLocation(Location location)
        {
            return MapboxLocationMappings.MapToLocation(
                location,
                isSimulated: this.mapboxAndroidConfiguration.AreLocationsSimulated);
        }

        // A provider first gives the last location that it knows, which can be where an earlier trip ended.
        // The ones after it are new, even if the clock of the GPS is behind.
        private static bool IsOld(Location location) =>
            DateTimeOffset.UtcNow - location.RecordedAt > maximumAge;

        private static bool IsProviderException(Exception exception)
        {
            return exception is ILocationProviderValidationException
                or ILocationProviderDependencyException
                or ILocationProviderServiceException;
        }

        private sealed class CancelableSource : Java.Lang.Object, ICancelable
        {
            private readonly CancellationTokenSource cancellationTokenSource;

            public CancelableSource(CancellationTokenSource cancellationTokenSource) =>
                this.cancellationTokenSource = cancellationTokenSource;

            public void Cancel() =>
                this.cancellationTokenSource.Cancel();
        }
    }
}
