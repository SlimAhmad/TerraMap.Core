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
    internal sealed class SearchSelectionCallback : Java.Lang.Object, ISearchSelectionCallback
    {
        internal TaskCompletionSource<IList<SearchResult>> Answer { get; } =
            MapboxCall.CreateAnswer<IList<SearchResult>>();

        public void OnResult(SearchSuggestion suggestion, SearchResult result, ResponseInfo responseInfo) =>
            Answer.TrySetResult([result]);

        public void OnResults(
            SearchSuggestion suggestion,
            IList<SearchResult> results,
            ResponseInfo responseInfo) =>
            Answer.TrySetResult(results);

        // Picking a suggested search, such as a better spelling, gives more suggestions and no place.
        public void OnSuggestions(IList<SearchSuggestion> suggestions, ResponseInfo responseInfo) =>
            Answer.TrySetResult([]);

        public void OnError(Java.Lang.Exception e) =>
            MapboxSearchErrors.SetError(Answer, e);
    }
}
