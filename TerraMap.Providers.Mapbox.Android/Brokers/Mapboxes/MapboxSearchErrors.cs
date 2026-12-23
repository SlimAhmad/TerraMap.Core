// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Com.Mapbox.Search.Common;

namespace TerraMap.Providers.Mapbox.Android.Brokers.Mapboxes
{
    internal static class MapboxSearchErrors
    {
        // The services understand the errors of Mapbox's web API, so the SDK's take the same shape.
        internal static void SetError<T>(TaskCompletionSource<T> answer, Java.Lang.Exception exception)
        {
            if (exception is SearchCancellationException)
            {
                answer.TrySetCanceled();
            }
            else
            {
                answer.TrySetException(MapToException(exception));
            }
        }

        private static Exception MapToException(Java.Lang.Exception exception)
        {
            return exception switch
            {
                SearchRequestException searchRequestException =>
                    new HttpRequestException(
                        searchRequestException.Message,
                        inner: searchRequestException,
                        statusCode: (HttpStatusCode)searchRequestException.Code),

                Java.IO.IOException ioException =>
                    new HttpRequestException(ioException.Message, inner: ioException),

                _ => exception
            };
        }
    }
}
