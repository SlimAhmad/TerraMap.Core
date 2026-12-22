// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Microsoft.Maui.Dispatching;

namespace TerraMap.Maui.Tests.Unit.Dispatchers
{
    /// <summary>
    /// Stands in for the UI thread. It runs every action at once.
    /// </summary>
    public class ImmediateDispatcherProvider : IDispatcherProvider
    {
        private static readonly IDispatcher dispatcher = new ImmediateDispatcher();

        public IDispatcher GetForCurrentThread() => dispatcher;

        private class ImmediateDispatcher : IDispatcher
        {
            public bool IsDispatchRequired => false;

            public bool Dispatch(Action action)
            {
                action();

                return true;
            }

            public bool DispatchDelayed(TimeSpan delay, Action action) =>
                Dispatch(action);

            public IDispatcherTimer CreateTimer() =>
                throw new NotSupportedException();
        }
    }
}
