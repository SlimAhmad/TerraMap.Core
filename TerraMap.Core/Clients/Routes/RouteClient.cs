// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Clients.Routes.Exceptions;
using TerraMap.Core.Models.Services.Processings.Routes.Exceptions;
using TerraMap.Core.Services.Processings.Routes;
using Xeptions;

namespace TerraMap.Core.Clients.Routes
{
    internal class RouteClient : IRouteClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public RouteClient(IServiceProvider serviceProvider) =>
            this.serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

        public ValueTask<List<Route>> RetrieveRoutesAsync(
            RouteRequest routeRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(routeProcessingService =>
                routeProcessingService.RetrieveRoutesAsync(routeRequest, cancellationToken));
        }

        public ValueTask<Route> RetrieveFastestRouteAsync(
            RouteRequest routeRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(routeProcessingService =>
                routeProcessingService.RetrieveFastestRouteAsync(routeRequest, cancellationToken));
        }

        private async ValueTask<T> TryCatchAsync<T>(Func<IRouteProcessingService, ValueTask<T>> returningFunction)
        {
            try
            {
                await using AsyncServiceScope serviceScope =
                    this.serviceScopeFactory.CreateAsyncScope();

                IRouteProcessingService routeProcessingService =
                    serviceScope.ServiceProvider.GetRequiredService<IRouteProcessingService>();

                return await returningFunction(routeProcessingService);
            }
            catch (RouteProcessingDependencyValidationException routeProcessingDependencyValidationException)
            {
                throw CreateRouteClientValidationException(
                    routeProcessingDependencyValidationException.InnerException as Xeption);
            }
            catch (RouteProcessingDependencyException routeProcessingDependencyException)
            {
                throw CreateRouteClientDependencyException(
                    routeProcessingDependencyException.InnerException as Xeption);
            }
            catch (RouteProcessingServiceException routeProcessingServiceException)
            {
                throw CreateRouteClientDependencyException(
                    routeProcessingServiceException.InnerException as Xeption);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                throw CreateRouteClientServiceException(exception);
            }
        }

        private static RouteClientValidationException CreateRouteClientValidationException(
            Xeption innerException)
        {
            return new RouteClientValidationException(
                message: "Route client validation error occurred, fix the errors and try again.",
                innerException: innerException,
                data: innerException.Data);
        }

        private static RouteClientDependencyException CreateRouteClientDependencyException(
            Xeption innerException)
        {
            return new RouteClientDependencyException(
                message: "Route client dependency error occurred, contact support.",
                innerException: innerException,
                data: innerException.Data);
        }

        private static RouteClientServiceException CreateRouteClientServiceException(Exception exception)
        {
            Xeption innerException =
                exception as Xeption ?? new Xeption(exception.Message, exception);

            return new RouteClientServiceException(
                message: "Route client service error occurred, contact support.",
                innerException: innerException,
                data: exception.Data);
        }
    }
}
