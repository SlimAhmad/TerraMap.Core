// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Locations;

namespace TerraMap.Abstractions.VehicleLocations
{
    /// <summary>
    /// Defines a source of the locations of many vehicles.
    /// </summary>
    /// <remarks>
    /// Exceptions thrown by implementations are expected to implement one of the following
    /// marker interfaces:
    /// <list type="bullet">
    ///   <item><description>
    ///     <see cref="Exceptions.IVehicleLocationProviderValidationException"/>: the source rejected the request.
    ///   </description></item>
    ///   <item><description>
    ///     <see cref="Exceptions.IVehicleLocationProviderDependencyException"/>: the source failed or can't be
    ///     reached.
    ///   </description></item>
    ///   <item><description>
    ///     <see cref="Exceptions.IVehicleLocationProviderServiceException"/>: the provider itself failed.
    ///   </description></item>
    /// </list>
    /// </remarks>
    public interface IVehicleLocationProvider
    {
        /// <summary>
        /// Gets the unique name of the provider.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Gets what the provider can tell about each vehicle.
        /// </summary>
        LocationCapabilities Capabilities { get; }

        /// <summary>
        /// Gets the locations of the vehicles that changed.
        /// </summary>
        /// <param name="vehicleLocationRequest">What to ask the source for.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The vehicles that changed, and the version to ask with next.</returns>
        /// <exception cref="Exceptions.IVehicleLocationProviderValidationException">
        /// Thrown when the source rejects the request.
        /// </exception>
        /// <exception cref="Exceptions.IVehicleLocationProviderDependencyException">
        /// Thrown when the source fails or can't be reached.
        /// </exception>
        /// <exception cref="Exceptions.IVehicleLocationProviderServiceException">
        /// Thrown when an unexpected fault occurs in the provider itself.
        /// </exception>
        ValueTask<VehicleLocationUpdate> GetVehicleLocationsAsync(
            VehicleLocationRequest vehicleLocationRequest,
            CancellationToken cancellationToken = default);
    }
}
