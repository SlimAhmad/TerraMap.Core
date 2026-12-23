// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using TerraMap.Abstractions.Locations;

namespace TerraMap.Samples.Avalonia.Brokers.Locations
{
    /// <summary>
    /// Tells where the device is.
    /// </summary>
    public interface ILocationBroker
    {
        event EventHandler<Location> LocationChanged;

        ValueTask StartListeningAsync();
    }
}
