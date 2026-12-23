// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace TerraMap.Abstractions.Places
{
    /// <summary>
    /// Defines a source of places.
    /// </summary>
    /// <remarks>
    /// Exceptions thrown by implementations are expected to implement one of the following
    /// marker interfaces:
    /// <list type="bullet">
    ///   <item><description>
    ///     <see cref="Exceptions.IPlaceProviderValidationException"/>: the source rejected the request.
    ///   </description></item>
    ///   <item><description>
    ///     <see cref="Exceptions.IPlaceProviderDependencyException"/>: the source failed or can't be reached.
    ///   </description></item>
    ///   <item><description>
    ///     <see cref="Exceptions.IPlaceProviderServiceException"/>: the provider itself failed.
    ///   </description></item>
    /// </list>
    /// </remarks>
    public interface IPlaceProvider
    {
        /// <summary>
        /// Gets the unique name of the provider.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Gets what the provider can do.
        /// </summary>
        PlaceCapabilities Capabilities { get; }

        /// <summary>
        /// Gets places from the source.
        /// </summary>
        /// <param name="placeRequest">What to ask the source for.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The places, best match first, or an empty list if nothing matches.</returns>
        /// <exception cref="Exceptions.IPlaceProviderValidationException">
        /// Thrown when the source rejects the request.
        /// </exception>
        /// <exception cref="Exceptions.IPlaceProviderDependencyException">
        /// Thrown when the source fails or can't be reached.
        /// </exception>
        /// <exception cref="Exceptions.IPlaceProviderServiceException">
        /// Thrown when an unexpected fault occurs in the provider itself.
        /// </exception>
        ValueTask<List<Place>> GetPlacesAsync(
            PlaceRequest placeRequest,
            CancellationToken cancellationToken = default);
    }
}
