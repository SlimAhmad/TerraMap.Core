// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;

namespace TerraMap.Abstractions.NavigationSessions
{
    /// <summary>
    /// Defines a source of turn-by-turn navigation.
    /// </summary>
    /// <remarks>
    /// Exceptions thrown by implementations are expected to implement one of the marker
    /// interfaces that the methods list.
    /// </remarks>
    public interface INavigationProvider
    {
        /// <summary>
        /// Gets the unique name of the provider.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Gets what the provider can do.
        /// </summary>
        NavigationCapabilities Capabilities { get; }

        /// <summary>
        /// Starts a trip from the current location.
        /// </summary>
        /// <param name="navigationRequest">What to navigate to.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation. It doesn't end the trip.
        /// </param>
        /// <returns>The trip that started.</returns>
        /// <exception cref="Exceptions.INavigationProviderValidationException">
        /// Thrown when the provider rejects the request.
        /// </exception>
        /// <exception cref="Exceptions.INavigationProviderDependencyException">
        /// Thrown when something that the provider needs fails or can't be reached.
        /// </exception>
        /// <exception cref="Exceptions.INavigationProviderServiceException">
        /// Thrown when an unexpected fault occurs in the provider itself.
        /// </exception>
        ValueTask<NavigationSession> StartNavigationSessionAsync(
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Waits for the next location and gets how far the trip has come.
        /// </summary>
        /// <param name="navigationSessionId">The id of the trip.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation. It doesn't end the trip.
        /// </param>
        /// <returns>The progress at the new location.</returns>
        /// <exception cref="Exceptions.INavigationProviderValidationException">
        /// Thrown when the provider rejects the request.
        /// </exception>
        /// <exception cref="Exceptions.INavigationProviderDependencyException">
        /// Thrown when something that the provider needs fails or can't be reached.
        /// </exception>
        /// <exception cref="Exceptions.INavigationProviderServiceException">
        /// Thrown when an unexpected fault occurs in the provider itself.
        /// </exception>
        ValueTask<NavigationProgress> GetNavigationProgressAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Ends a trip.
        /// </summary>
        /// <param name="navigationSessionId">The id of the trip.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation. It doesn't end the trip.
        /// </param>
        /// <returns>The trip that ended.</returns>
        /// <exception cref="Exceptions.INavigationProviderValidationException">
        /// Thrown when the provider rejects the request.
        /// </exception>
        /// <exception cref="Exceptions.INavigationProviderDependencyException">
        /// Thrown when something that the provider needs fails or can't be reached.
        /// </exception>
        /// <exception cref="Exceptions.INavigationProviderServiceException">
        /// Thrown when an unexpected fault occurs in the provider itself.
        /// </exception>
        ValueTask<NavigationSession> StopNavigationSessionAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default);
    }
}
