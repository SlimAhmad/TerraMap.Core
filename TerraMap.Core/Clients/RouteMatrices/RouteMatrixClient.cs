// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Core.Models.Clients.RouteMatrices.Exceptions;
using TerraMap.Core.Models.Services.Foundations.RouteMatrices.Exceptions;
using TerraMap.Core.Services.Foundations.RouteMatrices;
using Xeptions;

namespace TerraMap.Core.Clients.RouteMatrices
{
    internal class RouteMatrixClient : IRouteMatrixClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public RouteMatrixClient(IServiceProvider serviceProvider) =>
            this.serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

        public ValueTask<RouteMatrix> RetrieveRouteMatrixAsync(
            RouteMatrixRequest routeMatrixRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(routeMatrixService =>
                routeMatrixService.RetrieveRouteMatrixAsync(routeMatrixRequest, cancellationToken));
        }

        private async ValueTask<T> TryCatchAsync<T>(Func<IRouteMatrixService, ValueTask<T>> returningFunction)
        {
            try
            {
                await using AsyncServiceScope serviceScope =
                    this.serviceScopeFactory.CreateAsyncScope();

                IRouteMatrixService routeMatrixService =
                    serviceScope.ServiceProvider.GetRequiredService<IRouteMatrixService>();

                return await returningFunction(routeMatrixService);
            }
            catch (RouteMatrixValidationException routeMatrixValidationException)
            {
                throw CreateRouteMatrixClientValidationException(
                    routeMatrixValidationException.InnerException as Xeption);
            }
            catch (RouteMatrixDependencyValidationException routeMatrixDependencyValidationException)
            {
                throw CreateRouteMatrixClientValidationException(
                    routeMatrixDependencyValidationException.InnerException as Xeption);
            }
        }

        private static RouteMatrixClientValidationException CreateRouteMatrixClientValidationException(
            Xeption innerException)
        {
            return new RouteMatrixClientValidationException(
                message: "Route matrix client validation error occurred, fix the errors and try again.",
                innerException: innerException,
                data: innerException.Data);
        }
    }
}
