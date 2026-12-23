// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace TerraMap.Abstractions.MatchedRoutes
{
    /// <summary>
    /// Defines a source of matched routes.
    /// </summary>
    /// <remarks>
    /// Exceptions thrown by implementations are expected to implement one of the following
    /// marker interfaces:
    /// <list type="bullet">
    ///   <item><description>
    ///     <see cref="Exceptions.IMatchedRouteProviderValidationException"/>: the source rejected the request.
    ///   </description></item>
    ///   <item><description>
    ///     <see cref="Exceptions.IMatchedRouteProviderDependencyException"/>: the source failed or can't be reached.
    ///   </description></item>
    ///   <item><description>
    ///     <see cref="Exceptions.IMatchedRouteProviderServiceException"/>: the provider itself failed.
    ///   </description></item>
    /// </list>
    /// </remarks>
    public interface IMatchedRouteProvider
    {
        /// <summary>
        /// Gets the unique name of the provider.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Gets what the provider can do.
        /// </summary>
        MatchedRouteCapabilities Capabilities { get; }

        /// <summary>
        /// Gets matched routes from the source.
        /// </summary>
        /// <param name="matchedRouteRequest">What to ask the source for.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>
        /// The roads that the trace followed, or an empty list if none match. A trace with gaps can have
        /// more than one part.
        /// </returns>
        /// <exception cref="Exceptions.IMatchedRouteProviderValidationException">
        /// Thrown when the source rejects the request.
        /// </exception>
        /// <exception cref="Exceptions.IMatchedRouteProviderDependencyException">
        /// Thrown when the source fails or can't be reached.
        /// </exception>
        /// <exception cref="Exceptions.IMatchedRouteProviderServiceException">
        /// Thrown when an unexpected fault occurs in the provider itself.
        /// </exception>
        ValueTask<List<MatchedRoute>> GetMatchedRoutesAsync(
            MatchedRouteRequest matchedRouteRequest,
            CancellationToken cancellationToken = default);
    }
}
