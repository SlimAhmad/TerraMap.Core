// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Com.Mapbox.Navigation.Base.Route;
using Com.Mapbox.Navigation.Core.Mapmatching;

namespace TerraMap.Providers.Mapbox.Android.Brokers.Mapboxes
{
    internal sealed class MapMatchingCallback : Java.Lang.Object, IMapMatchingAPICallback
    {
        internal TaskCompletionSource<IList<MapMatchingMatch>> Answer { get; } =
            MapboxCall.CreateAnswer<IList<MapMatchingMatch>>();

        public void Success(MapMatchingSuccessfulResult result) =>
            Answer.TrySetResult(result.Matches);

        public void OnCancel() =>
            Answer.TrySetCanceled();

        // The SDK doesn't tell a trace without roads from a failed connection.
        public void Failure(MapMatchingFailure failure)
        {
            Answer.TrySetException(new HttpRequestException(
                message: "Mapbox matched no roads or can't be reached. Its SDK doesn't say which."));
        }
    }
}
