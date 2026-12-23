// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Abstractions.Locations;
using TerraMap.Core.Models.Clients.Locations.Exceptions;
using TerraMap.Core.Models.Services.Processings.Locations.Exceptions;
using TerraMap.Core.Services.Processings.Locations;
using Xeptions;

namespace TerraMap.Core.Clients.Locations
{
    internal class LocationClient : ILocationClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public LocationClient(IServiceProvider serviceProvider) =>
            this.serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

        public ValueTask<Location> RetrieveLocationAsync(
            LocationRequest locationRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(locationProcessingService =>
                locationProcessingService.RetrieveLocationAsync(locationRequest, cancellationToken));
        }

        private async ValueTask<T> TryCatchAsync<T>(Func<ILocationProcessingService, ValueTask<T>> returningFunction)
        {
            try
            {
                await using AsyncServiceScope serviceScope =
                    this.serviceScopeFactory.CreateAsyncScope();

                ILocationProcessingService locationProcessingService =
                    serviceScope.ServiceProvider.GetRequiredService<ILocationProcessingService>();

                return await returningFunction(locationProcessingService);
            }
            catch (LocationProcessingDependencyValidationException locationProcessingDependencyValidationException)
            {
                throw CreateLocationClientValidationException(
                    locationProcessingDependencyValidationException.InnerException as Xeption);
            }
            catch (LocationProcessingDependencyException locationProcessingDependencyException)
            {
                throw CreateLocationClientDependencyException(
                    locationProcessingDependencyException.InnerException as Xeption);
            }
            catch (LocationProcessingServiceException locationProcessingServiceException)
            {
                throw CreateLocationClientDependencyException(
                    locationProcessingServiceException.InnerException as Xeption);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                throw CreateLocationClientServiceException(exception);
            }
        }

        private static LocationClientValidationException CreateLocationClientValidationException(
            Xeption innerException)
        {
            return new LocationClientValidationException(
                message: "Location client validation error occurred, fix the errors and try again.",
                innerException: innerException,
                data: innerException.Data);
        }

        private static LocationClientDependencyException CreateLocationClientDependencyException(
            Xeption innerException)
        {
            return new LocationClientDependencyException(
                message: "Location client dependency error occurred, contact support.",
                innerException: innerException,
                data: innerException.Data);
        }

        private static LocationClientServiceException CreateLocationClientServiceException(Exception exception)
        {
            Xeption innerException =
                exception as Xeption ?? new Xeption(exception.Message, exception);

            return new LocationClientServiceException(
                message: "Location client service error occurred, contact support.",
                innerException: innerException,
                data: exception.Data);
        }
    }
}
