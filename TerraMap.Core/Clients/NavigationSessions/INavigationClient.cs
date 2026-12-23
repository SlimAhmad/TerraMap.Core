// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Clients.NavigationSessions.Exceptions;

namespace TerraMap.Core.Clients.NavigationSessions
{
    /// <summary>
    /// Defines the client for turn-by-turn navigation.
    /// </summary>
    public interface INavigationClient
    {
        /// <summary>
        /// Retrieves the fastest route from the current location, to show before a trip starts.
        /// </summary>
        /// <param name="navigationRequest">Where to go and how. The trip starts at the current location.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The fastest route.</returns>
        /// <exception cref="NavigationClientValidationException">
        /// Thrown when the request is invalid, not supported or rejected, or when nothing is found.
        /// </exception>
        /// <exception cref="NavigationClientDependencyException">
        /// Thrown when a provider fails, times out or can't be reached.
        /// </exception>
        /// <exception cref="NavigationClientServiceException">
        /// Thrown when an unexpected fault occurs in the client.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<Route> RetrieveNavigationRouteAsync(
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Starts turn-by-turn navigation.
        /// </summary>
        /// <param name="navigationRequest">Where to go and how. The trip starts at the current location.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The session that started.</returns>
        /// <exception cref="NavigationClientValidationException">
        /// Thrown when the request is invalid, not supported or rejected, or when nothing is found.
        /// </exception>
        /// <exception cref="NavigationClientDependencyException">
        /// Thrown when a provider fails, times out or can't be reached.
        /// </exception>
        /// <exception cref="NavigationClientServiceException">
        /// Thrown when an unexpected fault occurs in the client.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<NavigationSession> StartNavigationSessionAsync(
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Starts turn-by-turn navigation to a place that matches a text.
        /// </summary>
        /// <param name="placeRequest">What to look for. The best match becomes the destination.</param>
        /// <param name="navigationRequest">
        /// How to travel, and the coordinates to visit before the place, if any.
        /// </param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The session that started.</returns>
        /// <exception cref="NavigationClientValidationException">
        /// Thrown when the request is invalid, not supported or rejected, or when nothing is found.
        /// </exception>
        /// <exception cref="NavigationClientDependencyException">
        /// Thrown when a provider fails, times out or can't be reached.
        /// </exception>
        /// <exception cref="NavigationClientServiceException">
        /// Thrown when an unexpected fault occurs in the client.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<NavigationSession> StartNavigationSessionToPlaceAsync(
            PlaceRequest placeRequest,
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Waits for the next location and retrieves how far the trip has come. Call it again and
        /// again until the status is <see cref="NavigationStatus.Arrived"/>, which ends the session.
        /// </summary>
        /// <param name="navigationSessionId">The id of the session.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The progress at the new location.</returns>
        /// <exception cref="NavigationClientValidationException">
        /// Thrown when the request is invalid, not supported or rejected, or when nothing is found.
        /// </exception>
        /// <exception cref="NavigationClientDependencyException">
        /// Thrown when a provider fails, times out or can't be reached.
        /// </exception>
        /// <exception cref="NavigationClientServiceException">
        /// Thrown when an unexpected fault occurs in the client.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<NavigationProgress> RetrieveNavigationProgressAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Ends a session before it arrives.
        /// </summary>
        /// <param name="navigationSessionId">The id of the session.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The session that ended.</returns>
        /// <exception cref="NavigationClientValidationException">
        /// Thrown when the request is invalid, not supported or rejected, or when nothing is found.
        /// </exception>
        /// <exception cref="NavigationClientDependencyException">
        /// Thrown when a provider fails, times out or can't be reached.
        /// </exception>
        /// <exception cref="NavigationClientServiceException">
        /// Thrown when an unexpected fault occurs in the client.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<NavigationSession> StopNavigationSessionAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default);
    }
}
