// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Com.Mapbox.Navigation.Core;

namespace TerraMap.Providers.Mapbox.Android.Brokers.Mapboxes
{
    internal sealed class TripSessionResetCallback : Java.Lang.Object, ITripSessionResetCallback
    {
        internal TaskCompletionSource<bool> Answer { get; } = MapboxCall.CreateAnswer<bool>();

        public void OnTripSessionReset() =>
            Answer.TrySetResult(true);
    }
}
