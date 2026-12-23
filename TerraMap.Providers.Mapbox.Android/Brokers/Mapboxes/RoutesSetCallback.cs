// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Android.Runtime;
using Com.Mapbox.Bindgen;
using Com.Mapbox.Navigation.Core;

namespace TerraMap.Providers.Mapbox.Android.Brokers.Mapboxes
{
    internal sealed class RoutesSetCallback : Java.Lang.Object, IRoutesSetCallback
    {
        internal TaskCompletionSource<bool> Answer { get; } = MapboxCall.CreateAnswer<bool>();

        public void OnRoutesSet(Expected result)
        {
            if (result.IsError)
            {
                Answer.TrySetException(new InvalidOperationException(
                    result.Error.JavaCast<RoutesSetError>().Message));
            }
            else
            {
                Answer.TrySetResult(true);
            }
        }
    }
}
