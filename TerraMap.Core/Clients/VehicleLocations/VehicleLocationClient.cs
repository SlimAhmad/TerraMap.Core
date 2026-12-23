// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Core.Models.Clients.VehicleLocations.Exceptions;
using TerraMap.Core.Models.Services.Foundations.VehicleLocations.Exceptions;
using TerraMap.Core.Services.Foundations.VehicleLocations;
using Xeptions;

namespace TerraMap.Core.Clients.VehicleLocations
{
    internal class VehicleLocationClient : IVehicleLocationClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public VehicleLocationClient(IServiceProvider serviceProvider) =>
            this.serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

        public ValueTask<VehicleLocationUpdate> RetrieveVehicleLocationsAsync(
            VehicleLocationRequest vehicleLocationRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(vehicleLocationService =>
                vehicleLocationService.RetrieveVehicleLocationsAsync(vehicleLocationRequest, cancellationToken));
        }

        private async ValueTask<T> TryCatchAsync<T>(Func<IVehicleLocationService, ValueTask<T>> returningFunction)
        {
            try
            {
                await using AsyncServiceScope serviceScope =
                    this.serviceScopeFactory.CreateAsyncScope();

                IVehicleLocationService vehicleLocationService =
                    serviceScope.ServiceProvider.GetRequiredService<IVehicleLocationService>();

                return await returningFunction(vehicleLocationService);
            }
            catch (VehicleLocationValidationException vehicleLocationValidationException)
            {
                throw CreateVehicleLocationClientValidationException(
                    vehicleLocationValidationException.InnerException as Xeption);
            }
            catch (VehicleLocationDependencyValidationException vehicleLocationDependencyValidationException)
            {
                throw CreateVehicleLocationClientValidationException(
                    vehicleLocationDependencyValidationException.InnerException as Xeption);
            }
            catch (VehicleLocationDependencyException vehicleLocationDependencyException)
            {
                throw CreateVehicleLocationClientDependencyException(
                    vehicleLocationDependencyException.InnerException as Xeption);
            }
            catch (VehicleLocationServiceException vehicleLocationServiceException)
            {
                throw CreateVehicleLocationClientDependencyException(
                    vehicleLocationServiceException.InnerException as Xeption);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                throw CreateVehicleLocationClientServiceException(exception);
            }
        }

        private static VehicleLocationClientValidationException CreateVehicleLocationClientValidationException(
            Xeption innerException)
        {
            return new VehicleLocationClientValidationException(
                message: "Vehicle location client validation error occurred, fix the errors and try again.",
                innerException: innerException,
                data: innerException.Data);
        }

        private static VehicleLocationClientDependencyException CreateVehicleLocationClientDependencyException(
            Xeption innerException)
        {
            return new VehicleLocationClientDependencyException(
                message: "Vehicle location client dependency error occurred, contact support.",
                innerException: innerException,
                data: innerException.Data);
        }

        private static VehicleLocationClientServiceException CreateVehicleLocationClientServiceException(
            Exception exception)
        {
            Xeption innerException =
                exception as Xeption ?? new Xeption(exception.Message, exception);

            return new VehicleLocationClientServiceException(
                message: "Vehicle location client service error occurred, contact support.",
                innerException: innerException,
                data: exception.Data);
        }
    }
}
