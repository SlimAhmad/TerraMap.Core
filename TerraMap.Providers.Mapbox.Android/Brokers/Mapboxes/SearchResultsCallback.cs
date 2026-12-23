// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using Com.Mapbox.Search;
using Com.Mapbox.Search.Result;

namespace TerraMap.Providers.Mapbox.Android.Brokers.Mapboxes
{
    internal sealed class SearchResultsCallback : Java.Lang.Object, ISearchCallback
    {
        internal TaskCompletionSource<IList<SearchResult>> Answer { get; } =
            MapboxCall.CreateAnswer<IList<SearchResult>>();

        public void OnResults(IList<SearchResult> results, ResponseInfo responseInfo) =>
            Answer.TrySetResult(results);

        public void OnError(Java.Lang.Exception e) =>
            MapboxSearchErrors.SetError(Answer, e);
    }
}
