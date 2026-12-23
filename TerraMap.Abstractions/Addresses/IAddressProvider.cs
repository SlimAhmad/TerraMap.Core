// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace TerraMap.Abstractions.Addresses
{
    /// <summary>
    /// Defines a source of addresses.
    /// </summary>
    /// <remarks>
    /// Exceptions thrown by implementations are expected to implement one of the following
    /// marker interfaces:
    /// <list type="bullet">
    ///   <item><description>
    ///     <see cref="Exceptions.IAddressProviderValidationException"/>: the source rejected the request.
    ///   </description></item>
    ///   <item><description>
    ///     <see cref="Exceptions.IAddressProviderDependencyException"/>: the source failed or can't be reached.
    ///   </description></item>
    ///   <item><description>
    ///     <see cref="Exceptions.IAddressProviderServiceException"/>: the provider itself failed.
    ///   </description></item>
    /// </list>
    /// </remarks>
    public interface IAddressProvider
    {
        /// <summary>
        /// Gets the unique name of the provider.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Gets what the provider can do.
        /// </summary>
        AddressCapabilities Capabilities { get; }

        /// <summary>
        /// Gets addresses from the source.
        /// </summary>
        /// <param name="addressRequest">What to ask the source for.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The addresses, best match first, or an empty list if nothing matches.</returns>
        /// <exception cref="Exceptions.IAddressProviderValidationException">
        /// Thrown when the source rejects the request.
        /// </exception>
        /// <exception cref="Exceptions.IAddressProviderDependencyException">
        /// Thrown when the source fails or can't be reached.
        /// </exception>
        /// <exception cref="Exceptions.IAddressProviderServiceException">
        /// Thrown when an unexpected fault occurs in the provider itself.
        /// </exception>
        ValueTask<List<Address>> GetAddressesAsync(
            AddressRequest addressRequest,
            CancellationToken cancellationToken = default);
    }
}
