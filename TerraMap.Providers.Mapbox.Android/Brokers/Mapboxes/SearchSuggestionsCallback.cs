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
    internal sealed class SearchSuggestionsCallback : Java.Lang.Object, ISearchSuggestionsCallback
    {
        internal TaskCompletionSource<IList<SearchSuggestion>> Answer { get; } =
            MapboxCall.CreateAnswer<IList<SearchSuggestion>>();

        public void OnSuggestions(IList<SearchSuggestion> suggestions, ResponseInfo responseInfo) =>
            Answer.TrySetResult(suggestions);

        public void OnError(Java.Lang.Exception e) =>
            MapboxSearchErrors.SetError(Answer, e);
    }
}
