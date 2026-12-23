// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Core.Models.Clients.Places.Exceptions;

namespace TerraMap.Core.Clients.Places
{
    /// <summary>
    /// Defines the client for places and addresses.
    /// </summary>
    public interface IPlaceClient
    {
        /// <summary>
        /// Retrieves the places that match a text.
        /// </summary>
        /// <param name="placeRequest">What to ask the place provider for.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The places, best match first, or an empty list if nothing matches.</returns>
        /// <exception cref="PlaceClientValidationException">
        /// Thrown when the request is invalid, not supported or rejected, or when nothing is found.
        /// </exception>
        /// <exception cref="PlaceClientDependencyException">
        /// Thrown when a provider fails, times out or can't be reached.
        /// </exception>
        /// <exception cref="PlaceClientServiceException">
        /// Thrown when an unexpected fault occurs in the client.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<List<Place>> RetrievePlacesAsync(
            PlaceRequest placeRequest,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves the addresses that match a text, or the address at a coordinate.
        /// </summary>
        /// <param name="addressRequest">What to ask the address provider for.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The addresses, best match first, or an empty list if nothing matches.</returns>
        /// <exception cref="PlaceClientValidationException">
        /// Thrown when the request is invalid, not supported or rejected, or when nothing is found.
        /// </exception>
        /// <exception cref="PlaceClientDependencyException">
        /// Thrown when a provider fails, times out or can't be reached.
        /// </exception>
        /// <exception cref="PlaceClientServiceException">
        /// Thrown when an unexpected fault occurs in the client.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<List<Address>> RetrieveAddressesAsync(
            AddressRequest addressRequest,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves the places that match a text or, if there are none, the addresses that match
        /// it. It needs a place provider and an address provider.
        /// </summary>
        /// <param name="placeRequest">What to ask the place provider for.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>
        /// The places or addresses, best match first, or an empty list if nothing matches.
        /// </returns>
        /// <exception cref="PlaceClientValidationException">
        /// Thrown when the request is invalid, not supported or rejected, or when nothing is found.
        /// </exception>
        /// <exception cref="PlaceClientDependencyException">
        /// Thrown when a provider fails, times out or can't be reached.
        /// </exception>
        /// <exception cref="PlaceClientServiceException">
        /// Thrown when an unexpected fault occurs in the client.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<List<Place>> RetrievePlacesOrAddressesAsync(
            PlaceRequest placeRequest,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves suggestions for a text that someone is still typing. It needs a place
        /// suggestion provider.
        /// </summary>
        /// <param name="placeSuggestionRequest">What to ask the place suggestion provider for.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The suggestions, best match first, or an empty list if nothing matches.</returns>
        /// <exception cref="PlaceClientValidationException">
        /// Thrown when the request is invalid, not supported or rejected, or when nothing is found.
        /// </exception>
        /// <exception cref="PlaceClientDependencyException">
        /// Thrown when a provider fails, times out or can't be reached.
        /// </exception>
        /// <exception cref="PlaceClientServiceException">
        /// Thrown when an unexpected fault occurs in the client.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<List<PlaceSuggestion>> RetrievePlaceSuggestionsAsync(
            PlaceSuggestionRequest placeSuggestionRequest,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves the place that a suggestion stands for.
        /// </summary>
        /// <param name="placeSuggestion">One of the latest suggestions, as it was returned.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The place, with its coordinate.</returns>
        /// <exception cref="PlaceClientValidationException">
        /// Thrown when the request is invalid, not supported or rejected, or when nothing is found.
        /// </exception>
        /// <exception cref="PlaceClientDependencyException">
        /// Thrown when a provider fails, times out or can't be reached.
        /// </exception>
        /// <exception cref="PlaceClientServiceException">
        /// Thrown when an unexpected fault occurs in the client.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<Place> RetrievePlaceAsync(
            PlaceSuggestion placeSuggestion,
            CancellationToken cancellationToken = default);
    }
}
