// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Abstractions.Geofences;
using TerraMap.Core.Models.Clients.GeofenceAlerts.Exceptions;
using TerraMap.Core.Models.Services.Processings.GeofenceAlerts.Exceptions;
using TerraMap.Core.Services.Processings.GeofenceAlerts;
using Xeptions;

namespace TerraMap.Core.Clients.GeofenceAlerts
{
    internal class GeofenceAlertClient : IGeofenceAlertClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public GeofenceAlertClient(IServiceProvider serviceProvider) =>
            this.serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

        public ValueTask<List<GeofenceAlert>> TrackVehicleLocationsAsync(
            GeofenceAlertRequest geofenceAlertRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(geofenceAlertProcessingService =>
                geofenceAlertProcessingService.TrackVehicleLocationsAsync(
                    geofenceAlertRequest,
                    cancellationToken));
        }

        public ValueTask<List<string>> RemoveVehicleByIdAsync(
            string vehicleId,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(geofenceAlertProcessingService =>
                geofenceAlertProcessingService.RemoveVehicleByIdAsync(vehicleId, cancellationToken));
        }

        private async ValueTask<T> TryCatchAsync<T>(
            Func<IGeofenceAlertProcessingService, ValueTask<T>> returningFunction)
        {
            try
            {
                await using AsyncServiceScope serviceScope =
                    this.serviceScopeFactory.CreateAsyncScope();

                IGeofenceAlertProcessingService geofenceAlertProcessingService =
                    serviceScope.ServiceProvider.GetRequiredService<IGeofenceAlertProcessingService>();

                return await returningFunction(geofenceAlertProcessingService);
            }
            catch (GeofenceAlertProcessingValidationException geofenceAlertProcessingValidationException)
            {
                throw CreateGeofenceAlertClientValidationException(
                    geofenceAlertProcessingValidationException.InnerException as Xeption);
            }
            catch (
                GeofenceAlertProcessingDependencyValidationException
                    geofenceAlertProcessingDependencyValidationException)
            {
                throw CreateGeofenceAlertClientValidationException(
                    geofenceAlertProcessingDependencyValidationException.InnerException as Xeption);
            }
            catch (GeofenceAlertProcessingDependencyException geofenceAlertProcessingDependencyException)
            {
                throw CreateGeofenceAlertClientDependencyException(
                    geofenceAlertProcessingDependencyException.InnerException as Xeption);
            }
            catch (GeofenceAlertProcessingServiceException geofenceAlertProcessingServiceException)
            {
                throw CreateGeofenceAlertClientDependencyException(
                    geofenceAlertProcessingServiceException.InnerException as Xeption);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                throw CreateGeofenceAlertClientServiceException(exception);
            }
        }

        private static GeofenceAlertClientValidationException CreateGeofenceAlertClientValidationException(
            Xeption innerException)
        {
            return new GeofenceAlertClientValidationException(
                message: "Geofence alert client validation error occurred, fix the errors and try again.",
                innerException: innerException,
                data: innerException.Data);
        }

        private static GeofenceAlertClientDependencyException CreateGeofenceAlertClientDependencyException(
            Xeption innerException)
        {
            return new GeofenceAlertClientDependencyException(
                message: "Geofence alert client dependency error occurred, contact support.",
                innerException: innerException,
                data: innerException.Data);
        }

        private static GeofenceAlertClientServiceException CreateGeofenceAlertClientServiceException(
            Exception exception)
        {
            Xeption innerException =
                exception as Xeption ?? new Xeption(exception.Message, exception);

            return new GeofenceAlertClientServiceException(
                message: "Geofence alert client service error occurred, contact support.",
                innerException: innerException,
                data: exception.Data);
        }
    }
}
