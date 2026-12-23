// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Places;

namespace TerraMap.Abstractions.PlaceSuggestions
{
    /// <summary>
    /// Defines a source of suggestions for a person who is typing the name of a place or address.
    /// </summary>
    /// <remarks>
    /// Exceptions thrown by implementations are expected to implement one of the following
    /// marker interfaces:
    /// <list type="bullet">
    ///   <item><description>
    ///     <see cref="Exceptions.IPlaceSuggestionProviderValidationException"/>: the source rejected the request.
    ///   </description></item>
    ///   <item><description>
    ///     <see cref="Exceptions.IPlaceSuggestionProviderDependencyException"/>: the source failed or can't be reached.
    ///   </description></item>
    ///   <item><description>
    ///     <see cref="Exceptions.IPlaceSuggestionProviderServiceException"/>: the provider itself failed.
    ///   </description></item>
    /// </list>
    /// </remarks>
    public interface IPlaceSuggestionProvider
    {
        /// <summary>
        /// Gets the unique name of the provider.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Gets what the provider can do.
        /// </summary>
        PlaceSuggestionCapabilities Capabilities { get; }

        /// <summary>
        /// Gets suggestions for the text that a person has typed so far.
        /// </summary>
        /// <param name="placeSuggestionRequest">What to ask the source for.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The suggestions, best match first, or an empty list if nothing matches.</returns>
        /// <exception cref="Exceptions.IPlaceSuggestionProviderValidationException">
        /// Thrown when the source rejects the request.
        /// </exception>
        /// <exception cref="Exceptions.IPlaceSuggestionProviderDependencyException">
        /// Thrown when the source fails or can't be reached.
        /// </exception>
        /// <exception cref="Exceptions.IPlaceSuggestionProviderServiceException">
        /// Thrown when an unexpected fault occurs in the provider itself.
        /// </exception>
        ValueTask<List<PlaceSuggestion>> GetPlaceSuggestionsAsync(
            PlaceSuggestionRequest placeSuggestionRequest,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the place of a suggestion that the person has chosen.
        /// </summary>
        /// <param name="placeSuggestion">One of the suggestions that the provider returned last.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The place, with its coordinate.</returns>
        /// <exception cref="Exceptions.IPlaceSuggestionProviderValidationException">
        /// Thrown when the source rejects the request, or no longer knows the suggestion.
        /// </exception>
        /// <exception cref="Exceptions.IPlaceSuggestionProviderDependencyException">
        /// Thrown when the source fails or can't be reached.
        /// </exception>
        /// <exception cref="Exceptions.IPlaceSuggestionProviderServiceException">
        /// Thrown when an unexpected fault occurs in the provider itself.
        /// </exception>
        ValueTask<Place> GetPlaceAsync(
            PlaceSuggestion placeSuggestion,
            CancellationToken cancellationToken = default);
    }
}
