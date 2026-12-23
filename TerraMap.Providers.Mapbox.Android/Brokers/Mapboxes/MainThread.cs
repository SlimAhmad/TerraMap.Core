// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Android.OS;

namespace TerraMap.Providers.Mapbox.Android.Brokers.Mapboxes
{
    // Mapbox's navigation engine only works on the app's main thread.
    internal static class MainThread
    {
        private static readonly Handler handler = new Handler(Looper.MainLooper);

        internal static Task<T> RunAsync<T>(Func<T> function)
        {
            var taskCompletionSource =
                new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);

            Post(() =>
            {
                try
                {
                    taskCompletionSource.TrySetResult(function());
                }
                catch (Exception exception)
                {
                    taskCompletionSource.TrySetException(exception);
                }
            });

            return taskCompletionSource.Task;
        }

        internal static void Post(Action action)
        {
            if (Looper.MainLooper.IsCurrentThread)
            {
                action();
            }
            else
            {
                handler.Post(action);
            }
        }
    }
}
