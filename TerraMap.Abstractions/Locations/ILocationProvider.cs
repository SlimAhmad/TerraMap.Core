// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;

namespace TerraMap.Abstractions.Locations
{
    /// <summary>
    /// Defines a source of locations.
    /// </summary>
    /// <remarks>
    /// Exceptions thrown by implementations are expected to implement one of the following
    /// marker interfaces:
    /// <list type="bullet">
    ///   <item><description>
    ///     <see cref="Exceptions.ILocationProviderValidationException"/>: the source rejected the request.
    ///   </description></item>
    ///   <item><description>
    ///     <see cref="Exceptions.ILocationProviderDependencyException"/>: the source failed or can't be reached.
    ///   </description></item>
    ///   <item><description>
    ///     <see cref="Exceptions.ILocationProviderServiceException"/>: the provider itself failed.
    ///   </description></item>
    /// </list>
    /// </remarks>
    public interface ILocationProvider
    {
        /// <summary>
        /// Gets the unique name of the provider.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Gets what the provider can do.
        /// </summary>
        LocationCapabilities Capabilities { get; }

        /// <summary>
        /// Gets locations from the source.
        /// </summary>
        /// <param name="locationRequest">What to ask the source for.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The location, or null if it isn't known.</returns>
        /// <exception cref="Exceptions.ILocationProviderValidationException">
        /// Thrown when the source rejects the request.
        /// </exception>
        /// <exception cref="Exceptions.ILocationProviderDependencyException">
        /// Thrown when the source fails or can't be reached.
        /// </exception>
        /// <exception cref="Exceptions.ILocationProviderServiceException">
        /// Thrown when an unexpected fault occurs in the provider itself.
        /// </exception>
        ValueTask<Location> GetLocationAsync(
            LocationRequest locationRequest,
            CancellationToken cancellationToken = default);
    }
}
