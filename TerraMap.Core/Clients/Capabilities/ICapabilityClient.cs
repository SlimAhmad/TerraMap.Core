// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using System.Threading;
using System;
using TerraMap.Core.Models.Clients.Capabilities.Exceptions;
using TerraMap.Core.Models.Services.Foundations.Capabilities;

namespace TerraMap.Core.Clients.Capabilities
{
    /// <summary>
    /// Defines the client for capabilities.
    /// </summary>
    public interface ICapabilityClient
    {
        /// <summary>
        /// Retrieves what the registered providers can do.
        /// </summary>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The capabilities of every provider type.</returns>
        /// <exception cref="CapabilityClientDependencyException">
        /// Thrown when a provider fails, times out or can't be reached.
        /// </exception>
        /// <exception cref="CapabilityClientServiceException">
        /// Thrown when an unexpected fault occurs in the client.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<MapCapabilities> RetrieveMapCapabilitiesAsync(
            CancellationToken cancellationToken = default);
    }
}
