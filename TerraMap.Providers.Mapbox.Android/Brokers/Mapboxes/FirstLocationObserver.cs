// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Com.Mapbox.Common.Location;

namespace TerraMap.Providers.Mapbox.Android.Brokers.Mapboxes
{
    internal sealed class FirstLocationObserver : Java.Lang.Object, ILocationObserver, IGetLocationCallback
    {
        private static readonly TimeSpan maximumAge = TimeSpan.FromSeconds(10);

        internal TaskCompletionSource<LocationCls> Answer { get; } = MapboxCall.CreateAnswer<LocationCls>();

        public void OnLocationUpdateReceived(IList<LocationCls> p0)
        {
            if (p0.LastOrDefault() is { } location)
            {
                Answer.TrySetResult(location);
            }
        }

        // The last known location can be hours old, and a trip must not start from there.
        public void Run(LocationCls p0)
        {
            if (p0 is not null && GetAge(p0) <= maximumAge)
            {
                Answer.TrySetResult(p0);
            }
        }

        private static TimeSpan GetAge(LocationCls location) =>
            DateTimeOffset.UtcNow - DateTimeOffset.FromUnixTimeMilliseconds(location.Timestamp);
    }
}
