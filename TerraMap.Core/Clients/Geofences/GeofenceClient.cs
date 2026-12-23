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
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Core.Models.Clients.Geofences.Exceptions;
using TerraMap.Core.Models.Services.Processings.Geofences.Exceptions;
using TerraMap.Core.Services.Processings.Geofences;
using Xeptions;

namespace TerraMap.Core.Clients.Geofences
{
    internal class GeofenceClient : IGeofenceClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public GeofenceClient(IServiceProvider serviceProvider) =>
            this.serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

        public ValueTask<List<Geofence>> RetrieveGeofencesByLocationAsync(
            List<Geofence> geofences,
            LocationRequest locationRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(geofenceProcessingService =>
                geofenceProcessingService.RetrieveGeofencesByLocationAsync(
                    geofences,
                    locationRequest,
                    cancellationToken));
        }

        public ValueTask<List<Geofence>> RetrieveGeofencesByCoordinateAsync(
            List<Geofence> geofences,
            Coordinate coordinate,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(geofenceProcessingService =>
                geofenceProcessingService.RetrieveGeofencesByCoordinateAsync(geofences, coordinate, cancellationToken));
        }

        private async ValueTask<T> TryCatchAsync<T>(Func<IGeofenceProcessingService, ValueTask<T>> returningFunction)
        {
            try
            {
                await using AsyncServiceScope serviceScope =
                    this.serviceScopeFactory.CreateAsyncScope();

                IGeofenceProcessingService geofenceProcessingService =
                    serviceScope.ServiceProvider.GetRequiredService<IGeofenceProcessingService>();

                return await returningFunction(geofenceProcessingService);
            }
            catch (GeofenceProcessingValidationException geofenceProcessingValidationException)
            {
                throw CreateGeofenceClientValidationException(
                    geofenceProcessingValidationException.InnerException as Xeption);
            }
            catch (GeofenceProcessingDependencyValidationException geofenceProcessingDependencyValidationException)
            {
                throw CreateGeofenceClientValidationException(
                    geofenceProcessingDependencyValidationException.InnerException as Xeption);
            }
            catch (GeofenceProcessingDependencyException geofenceProcessingDependencyException)
            {
                throw CreateGeofenceClientDependencyException(
                    geofenceProcessingDependencyException.InnerException as Xeption);
            }
            catch (GeofenceProcessingServiceException geofenceProcessingServiceException)
            {
                throw CreateGeofenceClientDependencyException(
                    geofenceProcessingServiceException.InnerException as Xeption);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                throw CreateGeofenceClientServiceException(exception);
            }
        }

        private static GeofenceClientValidationException CreateGeofenceClientValidationException(
            Xeption innerException)
        {
            return new GeofenceClientValidationException(
                message: "Geofence client validation error occurred, fix the errors and try again.",
                innerException: innerException,
                data: innerException.Data);
        }

        private static GeofenceClientDependencyException CreateGeofenceClientDependencyException(
            Xeption innerException)
        {
            return new GeofenceClientDependencyException(
                message: "Geofence client dependency error occurred, contact support.",
                innerException: innerException,
                data: innerException.Data);
        }

        private static GeofenceClientServiceException CreateGeofenceClientServiceException(Exception exception)
        {
            Xeption innerException =
                exception as Xeption ?? new Xeption(exception.Message, exception);

            return new GeofenceClientServiceException(
                message: "Geofence client service error occurred, contact support.",
                innerException: innerException,
                data: exception.Data);
        }
    }
}
