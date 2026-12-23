// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;

namespace TerraMap.Providers.Mapbox.Android.Brokers.Mapboxes
{
    // Turns a call that answers through a callback into one that can be awaited, cancelled and timed out.
    internal static class MapboxCall
    {
        internal static TaskCompletionSource<T> CreateAnswer<T>() =>
            new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);

        internal static async ValueTask<T> RunAsync<T>(
            TaskCompletionSource<T> answer,
            Func<Action> start,
            TimeSpan timeout,
            CancellationToken cancellationToken)
        {
            using var cancellationTokenSource =
                CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            cancellationTokenSource.CancelAfter(timeout);
            CancellationToken linkedCancellationToken = cancellationTokenSource.Token;
            Action cancel = await MainThread.RunAsync(start);

            using CancellationTokenRegistration cancellationTokenRegistration =
                linkedCancellationToken.Register(() =>
                {
                    if (answer.TrySetCanceled(linkedCancellationToken))
                    {
                        MainThread.Post(cancel);
                    }
                });

            return await answer.Task;
        }
    }
}
